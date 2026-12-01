namespace Visanion.Modules.Interviews.Application.Interviews.StreamConsulReply;

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.InterviewTurns;

public sealed record StreamConsulReplyCommand(Guid InterviewId, Guid TurnId) : IStreamCommand<ConsulReplyEvent>;

internal sealed class StreamConsulReplyCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository repository,
    IFeedbackReportRepository feedbackReports,
    ICurrentUser currentUser,
    ConsulRequestBuilder requestBuilder,
    ILanguageModel languageModel,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider,
    IOptions<InterviewOptions> options) : IStreamCommandHandler<StreamConsulReplyCommand, ConsulReplyEvent>
{
    public async IAsyncEnumerable<ConsulReplyEvent> Handle(
        StreamConsulReplyCommand request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var interview = await repository.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null || !interview.IsOwnedBy(currentUser.UserId))
        {
            yield return ConsulReplyEvent.Failed(InterviewErrors.NotFound);
            yield break;
        }

        var turn = interview.FindTurn(request.TurnId);
        if (turn is null)
        {
            yield return ConsulReplyEvent.Failed(InterviewErrors.TurnNotFound);
            yield break;
        }

        if (turn.IsAsked)
        {
            yield return ConsulReplyEvent.Delta(turn.Question!);
            yield return Outcome(interview, turn);
            yield break;
        }

        var modelRequest = await BuildRequestAsync(interview, turn, cancellationToken);
        if (modelRequest.IsFailure)
        {
            yield return ConsulReplyEvent.Failed(modelRequest.Error);
            yield break;
        }

        var reply = new ConsulReplyText();
        ModelUsage? usage = null;

        await foreach (var chunk in languageModel.StreamAsync(modelRequest.Data, cancellationToken))
        {
            if (chunk.Error is not null)
            {
                usage = null;
                break;
            }

            if (!string.IsNullOrEmpty(chunk.TextDelta) && reply.Append(chunk.TextDelta) is { Length: > 0 } delta)
            {
                yield return ConsulReplyEvent.Delta(delta);
            }

            usage = chunk.Usage ?? usage;
        }

        if (usage is not null && reply.Flush() is { Length: > 0 } rest)
        {
            yield return ConsulReplyEvent.Delta(rest);
        }

        var saved = await SaveReplyAsync(interview, turn, reply, usage, cancellationToken);

        yield return saved.IsFailure ? ConsulReplyEvent.Failed(saved.Error) : Outcome(interview, turn);
    }

    private static ConsulReplyEvent Outcome(Interview interview, InterviewTurn turn) =>
        interview.IsInProgress || turn.IsAnswered
            ? ConsulReplyEvent.Completed(turn.Question!, turn.Warning)
            : ConsulReplyEvent.Finished(turn.Question, interview.TerminatedFor);

    private async Task<Result<ModelRequest>> BuildRequestAsync(
        Interview interview,
        InterviewTurn turn,
        CancellationToken cancellationToken)
    {
        if (interview.Interviewer != InterviewerKind.Ai)
        {
            return Result.Failure<ModelRequest>(InterviewErrors.NotAiInterview);
        }

        if (!interview.IsInProgress)
        {
            return Result.Failure<ModelRequest>(InterviewErrors.AlreadyFinished);
        }

        return await requestBuilder.BuildAsync(interview, turn, cancellationToken);
    }

    private async Task<Result> SaveReplyAsync(
        Interview interview,
        InterviewTurn turn,
        ConsulReplyText reply,
        ModelUsage? usage,
        CancellationToken cancellationToken)
    {
        var violation = reply.Violation;
        var concludes = violation is null && reply.IsClosing && interview.CanConclude;
        var ends = concludes || (violation is { } v && interview.HasUsedUpWarnings(v, options.Value.WarningLimit(v)));

        if (usage is null || (reply.Text.Length == 0 && !ends))
        {
            return Result.Failure(InterviewErrors.ModelUnavailable);
        }

        var utcNow = dateTimeProvider.UtcNow;

        var recorded = Record(interview, turn, reply.Text, violation, concludes, utcNow);
        if (recorded.IsFailure)
        {
            return recorded;
        }

        if (!interview.IsInProgress)
        {
            InterviewCompletion.Record(interview, feedbackReports, eventOutbox, utcNow);
        }

        eventOutbox.Add(InterviewIntegrationEvents.AiUsage(interview, InterviewIntegrationEvents.ConsulTurnPurpose, usage, utcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private Result Record(
        Interview interview,
        InterviewTurn turn,
        string text,
        ConductViolation? violation,
        bool concludes,
        DateTime utcNow)
    {
        if (violation is { } addressed)
        {
            return interview.AddressViolation(turn.Id, addressed, text, options.Value.WarningLimit(addressed), utcNow);
        }

        return concludes
            ? interview.Conclude(turn.Id, text, utcNow)
            : interview.AskQuestion(turn.Id, text, utcNow);
    }
}
