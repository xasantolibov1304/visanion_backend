namespace Visanion.Modules.Interviews.Application.Interviews.StreamConsulReply;

using System.Runtime.CompilerServices;
using System.Text;
using Visanion.Common.Application.Ai;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.InterviewTurns;

public sealed record StreamConsulReplyCommand(Guid InterviewId, Guid TurnId) : IStreamCommand<ConsulReplyEvent>;

internal sealed class StreamConsulReplyCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository repository,
    ICurrentUser currentUser,
    ConsulRequestBuilder requestBuilder,
    ILanguageModel languageModel,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider) : IStreamCommandHandler<StreamConsulReplyCommand, ConsulReplyEvent>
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
            yield return ConsulReplyEvent.Completed(turn.Question!);
            yield break;
        }

        var modelRequest = await BuildRequestAsync(interview, turn, cancellationToken);
        if (modelRequest.IsFailure)
        {
            yield return ConsulReplyEvent.Failed(modelRequest.Error);
            yield break;
        }

        var reply = new StringBuilder();
        ModelUsage? usage = null;

        await foreach (var chunk in languageModel.StreamAsync(modelRequest.Data, cancellationToken))
        {
            if (chunk.Error is not null)
            {
                usage = null;
                break;
            }

            if (!string.IsNullOrEmpty(chunk.TextDelta))
            {
                reply.Append(chunk.TextDelta);
                yield return ConsulReplyEvent.Delta(chunk.TextDelta);
            }

            usage = chunk.Usage ?? usage;
        }

        var saved = await SaveQuestionAsync(interview, turn, reply.ToString().Trim(), usage, cancellationToken);

        yield return saved.IsSuccess ? ConsulReplyEvent.Completed(turn.Question!) : ConsulReplyEvent.Failed(saved.Error);
    }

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

    private async Task<Result> SaveQuestionAsync(
        Interview interview,
        InterviewTurn turn,
        string question,
        ModelUsage? usage,
        CancellationToken cancellationToken)
    {
        if (usage is null || question.Length == 0)
        {
            return Result.Failure(InterviewErrors.ModelUnavailable);
        }

        var utcNow = dateTimeProvider.UtcNow;

        var asked = interview.AskQuestion(turn.Id, question, utcNow);
        if (asked.IsFailure)
        {
            return asked;
        }

        eventOutbox.Add(InterviewIntegrationEvents.AiUsage(interview, InterviewIntegrationEvents.ConsulTurnPurpose, usage, utcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
