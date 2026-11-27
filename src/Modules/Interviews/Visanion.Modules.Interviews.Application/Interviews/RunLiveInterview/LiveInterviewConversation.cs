namespace Visanion.Modules.Interviews.Application.Interviews.RunLiveInterview;

using System.Text;
using Visanion.Common.Application.Clock;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.InterviewTurns;

internal sealed class LiveInterviewConversation(
    Interview interview,
    ILiveInterviewChannel channel,
    IUnitOfWork unitOfWork,
    IFeedbackReportRepository feedbackReports,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider)
{
    private readonly StringBuilder _consulText = new();
    private readonly StringBuilder _applicantText = new();
    private bool _replyStarted;
    private bool _closingReply;
    private bool _hasUnsavedChanges;
    private bool _applicantLeft;

    internal async Task<Result> RunAsync(ILiveConsulSession session, CancellationToken cancellationToken)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var audio = ForwardApplicantAudioAsync(session, stop);
        var finished = false;

        try
        {
            await foreach (var liveEvent in session.ReadEventsAsync(stop.Token))
            {
                finished = await HandleAsync(liveEvent, stop.Token);
                if (finished)
                {
                    break;
                }
            }
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            finished = !interview.IsInProgress;
        }

        await stop.CancelAsync();
        await audio;
        await SaveIfChangedAsync();

        return finished || _applicantLeft ? Result.Success() : Result.Failure(InterviewErrors.LiveSessionEnded);
    }

    private async Task ForwardApplicantAudioAsync(ILiveConsulSession session, CancellationTokenSource stop)
    {
        try
        {
            await foreach (var chunk in channel.ReadApplicantAudioAsync(stop.Token))
            {
                await session.SendAudioAsync(chunk, stop.Token);
            }

            _applicantLeft = !stop.IsCancellationRequested;
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            _applicantLeft = false;
        }
        finally
        {
            await stop.CancelAsync();
        }
    }

    private async Task<bool> HandleAsync(LiveConsulEvent liveEvent, CancellationToken cancellationToken)
    {
        switch (liveEvent.Kind)
        {
            case LiveConsulEventKind.ConsulAudio:
                StartReply();
                await SendUnlessClosingAsync(() => channel.SendConsulAudioAsync(liveEvent.Audio!, cancellationToken));
                return false;
            case LiveConsulEventKind.ConsulText:
                StartReply();
                _consulText.Append(liveEvent.Text);
                await SendUnlessClosingAsync(() => channel.SendEventAsync(LiveInterviewEvent.ConsulSpeaking(liveEvent.Text!), cancellationToken));
                return false;
            case LiveConsulEventKind.ApplicantText:
                _applicantText.Append(liveEvent.Text);
                await channel.SendEventAsync(LiveInterviewEvent.ApplicantSpeaking(liveEvent.Text!), cancellationToken);
                return false;
            case LiveConsulEventKind.Interrupted:
                await SendUnlessClosingAsync(() => channel.SendEventAsync(LiveInterviewEvent.Interrupted(), cancellationToken));
                return await EndReplyAsync(cancellationToken);
            case LiveConsulEventKind.ConsulTurnEnded:
                return await EndReplyAsync(cancellationToken);
            case LiveConsulEventKind.Usage:
                RecordUsage(liveEvent);
                return false;
            default:
                return false;
        }
    }

    private void StartReply()
    {
        if (_replyStarted)
        {
            return;
        }

        _replyStarted = true;

        var turn = interview.CurrentTurn;
        _closingReply = turn.IsAsked && turn.Number >= interview.MaxTurns && _applicantText.Length > 0;
    }

    private Task SendUnlessClosingAsync(Func<Task> send) => _closingReply ? Task.CompletedTask : send();

    private async Task<bool> EndReplyAsync(CancellationToken cancellationToken)
    {
        _replyStarted = false;

        var question = Take(_consulText);
        var turn = interview.CurrentTurn;

        if (!turn.IsAsked)
        {
            _applicantText.Clear();
            await AskAsync(turn, question, cancellationToken);
            return false;
        }

        var answer = Take(_applicantText);

        return answer.Length > 0 && await AnswerAsync(turn, answer, question, cancellationToken);
    }

    private async Task AskAsync(InterviewTurn turn, string question, CancellationToken cancellationToken)
    {
        if (question.Length == 0 || interview.AskQuestion(turn.Id, question, dateTimeProvider.UtcNow).IsFailure)
        {
            return;
        }

        await SaveAsync(cancellationToken);
        await channel.SendEventAsync(LiveInterviewEvent.QuestionSaved(turn.Id, question), cancellationToken);
    }

    private async Task<bool> AnswerAsync(InterviewTurn turn, string answer, string nextQuestion, CancellationToken cancellationToken)
    {
        var utcNow = dateTimeProvider.UtcNow;
        var text = answer.Length > InterviewLimits.AnswerMaxLength ? answer[..InterviewLimits.AnswerMaxLength] : answer;

        if (interview.SubmitAnswer(text, utcNow).IsFailure)
        {
            return !interview.IsInProgress;
        }

        if (!interview.IsInProgress)
        {
            InterviewCompletion.Record(interview, feedbackReports, eventOutbox, utcNow);
            await SaveAsync(cancellationToken);
            await channel.SendEventAsync(LiveInterviewEvent.AnswerSaved(turn.Id, text, null), cancellationToken);
            await channel.SendEventAsync(LiveInterviewEvent.Finished(), cancellationToken);
            return true;
        }

        var nextTurn = interview.CurrentTurn;
        var asked = nextQuestion.Length > 0 && interview.AskQuestion(nextTurn.Id, nextQuestion, utcNow).IsSuccess;

        await SaveAsync(cancellationToken);
        await channel.SendEventAsync(LiveInterviewEvent.AnswerSaved(turn.Id, text, nextTurn.Id), cancellationToken);

        if (asked)
        {
            await channel.SendEventAsync(LiveInterviewEvent.QuestionSaved(nextTurn.Id, nextQuestion), cancellationToken);
        }

        return false;
    }

    private void RecordUsage(LiveConsulEvent liveEvent)
    {
        eventOutbox.Add(InterviewIntegrationEvents.AiUsage(
            interview,
            InterviewIntegrationEvents.LiveConsulPurpose,
            liveEvent.Usage!,
            dateTimeProvider.UtcNow));

        _hasUnsavedChanges = true;
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        await unitOfWork.SaveChangesAsync(cancellationToken);
        _hasUnsavedChanges = false;
    }

    private async Task SaveIfChangedAsync()
    {
        if (_hasUnsavedChanges)
        {
            await SaveAsync(CancellationToken.None);
        }
    }

    private static string Take(StringBuilder text)
    {
        var value = text.ToString().Trim();
        text.Clear();
        return value;
    }
}
