namespace Visanion.Modules.Interviews.Application.Interviews.RunLiveInterview;

using System.Text;
using Visanion.Common.Application.Clock;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.InterviewTurns;

internal sealed class LiveInterviewConversation(
    Interview interview,
    ILiveInterviewChannel channel,
    IUnitOfWork unitOfWork,
    IFeedbackReportRepository feedbackReports,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider,
    InterviewOptions options)
{
    private readonly StringBuilder _applicantText = new();
    private ConsulReplyText _consulText = new();
    private bool _replyStarted;
    private bool _closingReply;
    private bool _hasUnsavedChanges;
    private bool _applicantLeft;
    private bool _repeatMuted;
    private ConductViolation? _violation;

    internal async Task<Result> RunAsync(ILiveConsulSession session, CancellationToken cancellationToken)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var audio = ForwardApplicantAudioAsync(session, stop);
        var finished = false;

        try
        {
            await foreach (var liveEvent in session.ReadEventsAsync(stop.Token))
            {
                finished = await HandleAsync(liveEvent, session, stop.Token);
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

    private async Task<bool> HandleAsync(LiveConsulEvent liveEvent, ILiveConsulSession session, CancellationToken cancellationToken)
    {
        switch (liveEvent.Kind)
        {
            case LiveConsulEventKind.ConsulAudio when !_repeatMuted:
                StartReply();
                await SendUnlessClosingAsync(() => channel.SendConsulAudioAsync(liveEvent.Audio!, cancellationToken));
                return false;
            case LiveConsulEventKind.ConsulText when !_repeatMuted:
                StartReply();
                await SendConsulTextAsync(_consulText.Append(liveEvent.Text!), cancellationToken);
                return false;
            case LiveConsulEventKind.ApplicantText:
                _repeatMuted = false;
                _applicantText.Append(liveEvent.Text);
                await channel.SendEventAsync(LiveInterviewEvent.ApplicantSpeaking(liveEvent.Text!), cancellationToken);
                return false;
            case LiveConsulEventKind.Interrupted:
                await SendUnlessClosingAsync(() => channel.SendEventAsync(LiveInterviewEvent.Interrupted(), cancellationToken));
                return await EndReplyAsync(concluding: false, cancellationToken);
            case LiveConsulEventKind.ConsulTurnEnded:
                return await EndReplyAsync(concluding: false, cancellationToken);
            case LiveConsulEventKind.ConclusionRequested:
                return await ConcludeAsync(liveEvent.CallId!, session, cancellationToken);
            case LiveConsulEventKind.ConductFlagged:
                return await AddressViolationAsync(liveEvent.CallId!, liveEvent.Violation!.Value, session, cancellationToken);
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

    private Task SendConsulTextAsync(string text, CancellationToken cancellationToken) =>
        text.Length == 0
            ? Task.CompletedTask
            : SendUnlessClosingAsync(() => channel.SendEventAsync(LiveInterviewEvent.ConsulSpeaking(text), cancellationToken));

    private async Task<bool> ConcludeAsync(string callId, ILiveConsulSession session, CancellationToken cancellationToken)
    {
        if (await EndReplyAsync(concluding: true, cancellationToken))
        {
            return true;
        }

        await session.DeclineConclusionAsync(callId, cancellationToken);

        return false;
    }

    private async Task<bool> AddressViolationAsync(
        string callId,
        ConductViolation violation,
        ILiveConsulSession session,
        CancellationToken cancellationToken)
    {
        _violation = violation;

        var warningLimit = options.WarningLimit(violation);
        if (!interview.HasUsedUpWarnings(violation, warningLimit))
        {
            var warningsLeft = warningLimit - interview.WarningsFor(violation) - 1;
            _repeatMuted = _consulText.Text.Length > 0;
            await session.AcknowledgeWarningAsync(callId, warningsLeft, _repeatMuted, cancellationToken);
            return false;
        }

        if (await EndReplyAsync(concluding: true, cancellationToken))
        {
            return true;
        }

        await session.AcknowledgeWarningAsync(callId, 0, false, cancellationToken);

        return false;
    }

    private async Task<bool> EndReplyAsync(bool concluding, CancellationToken cancellationToken)
    {
        try
        {
            return await SaveReplyAsync(concluding, cancellationToken);
        }
        finally
        {
            _violation = null;
        }
    }

    private async Task<bool> SaveReplyAsync(bool concluding, CancellationToken cancellationToken)
    {
        _replyStarted = false;

        var consulReply = await TakeConsulReplyAsync(cancellationToken);
        var turn = interview.CurrentTurn;

        if (!turn.IsAsked)
        {
            _applicantText.Clear();

            if (concluding)
            {
                return await ConcludeOpenTurnAsync(turn, consulReply, cancellationToken);
            }

            await AskAsync(turn, consulReply, cancellationToken);
            return false;
        }

        var answer = Take(_applicantText);

        return answer.Length > 0 && await AnswerAsync(turn, answer, consulReply, concluding, cancellationToken);
    }

    private async Task<string> TakeConsulReplyAsync(CancellationToken cancellationToken)
    {
        await SendConsulTextAsync(_consulText.Flush(), cancellationToken);

        var reply = _consulText.Text;
        _consulText = new ConsulReplyText();

        return reply;
    }

    private async Task AskAsync(InterviewTurn turn, string question, CancellationToken cancellationToken)
    {
        if (question.Length == 0 || Ask(turn, question, dateTimeProvider.UtcNow).IsFailure)
        {
            return;
        }

        await SaveAsync(cancellationToken);
        await channel.SendEventAsync(LiveInterviewEvent.QuestionSaved(turn.Id, question, turn.Warning), cancellationToken);
    }

    private async Task<bool> ConcludeOpenTurnAsync(InterviewTurn turn, string closingRemark, CancellationToken cancellationToken)
    {
        var utcNow = dateTimeProvider.UtcNow;

        if (Close(turn, closingRemark, utcNow).IsFailure || interview.IsInProgress)
        {
            return false;
        }

        await FinishAsync(utcNow, null, cancellationToken);

        return true;
    }

    private async Task<bool> AnswerAsync(
        InterviewTurn turn,
        string answer,
        string consulReply,
        bool concluding,
        CancellationToken cancellationToken)
    {
        var utcNow = dateTimeProvider.UtcNow;
        var text = answer.Length > InterviewLimits.AnswerMaxLength ? answer[..InterviewLimits.AnswerMaxLength] : answer;

        if (interview.SubmitAnswer(text, utcNow).IsFailure)
        {
            return !interview.IsInProgress;
        }

        var nextTurn = interview.CurrentTurn;
        var concluded = !interview.IsInProgress
                        || (concluding && Close(nextTurn, consulReply, utcNow).IsSuccess && !interview.IsInProgress);

        if (concluded)
        {
            await FinishAsync(utcNow, LiveInterviewEvent.AnswerSaved(turn.Id, text, null), cancellationToken);
            return true;
        }

        var asked = !concluding
                    && consulReply.Length > 0
                    && Ask(nextTurn, consulReply, utcNow).IsSuccess;

        await SaveAsync(cancellationToken);
        await channel.SendEventAsync(LiveInterviewEvent.AnswerSaved(turn.Id, text, nextTurn.Id), cancellationToken);

        if (asked)
        {
            await channel.SendEventAsync(LiveInterviewEvent.QuestionSaved(nextTurn.Id, consulReply, nextTurn.Warning), cancellationToken);
        }

        return false;
    }

    private async Task FinishAsync(DateTime utcNow, LiveInterviewEvent? answerSaved, CancellationToken cancellationToken)
    {
        InterviewCompletion.Record(interview, feedbackReports, eventOutbox, utcNow);
        await SaveAsync(cancellationToken);

        if (answerSaved is not null)
        {
            await channel.SendEventAsync(answerSaved, cancellationToken);
        }

        await channel.SendEventAsync(LiveInterviewEvent.Finished(interview.TerminatedFor), cancellationToken);
    }

    private Result Ask(InterviewTurn turn, string question, DateTime utcNow) =>
        _violation is { } violation
            ? interview.AddressViolation(turn.Id, violation, question, options.WarningLimit(violation), utcNow)
            : interview.AskQuestion(turn.Id, question, utcNow);

    private Result Close(InterviewTurn turn, string closingRemark, DateTime utcNow) =>
        _violation is { } violation
            ? interview.AddressViolation(turn.Id, violation, closingRemark, options.WarningLimit(violation), utcNow)
            : interview.Conclude(turn.Id, closingRemark, utcNow);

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
