namespace Visanion.Modules.Interviews.Application.Interviews.RunLiveInterview;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record RunLiveInterviewCommand(Guid InterviewId, ILiveInterviewChannel Channel) : ICommand;

internal sealed class RunLiveInterviewCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository repository,
    IFeedbackReportRepository feedbackReports,
    ICurrentUser currentUser,
    ConsulRequestBuilder requestBuilder,
    ILiveConsul liveConsul,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider,
    IOptions<InterviewOptions> options) : ICommandHandler<RunLiveInterviewCommand>
{
    public async Task<Result> Handle(RunLiveInterviewCommand request, CancellationToken cancellationToken)
    {
        var interview = await repository.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null || !interview.IsOwnedBy(currentUser.UserId))
        {
            return Result.Failure(InterviewErrors.NotFound);
        }

        if (interview.Mode != InterviewMode.Voice)
        {
            return Result.Failure(InterviewErrors.NotVoiceInterview);
        }

        if (!interview.IsInProgress)
        {
            return Result.Failure(InterviewErrors.AlreadyFinished);
        }

        var setup = await BuildSetupAsync(interview, cancellationToken);
        if (setup.IsFailure)
        {
            return setup;
        }

        var connected = await liveConsul.ConnectAsync(setup.Data, cancellationToken);
        if (connected.IsFailure)
        {
            return connected;
        }

        await using var session = connected.Data;
        using var timeLimit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeLimit.CancelAfter(TimeSpan.FromMinutes(options.Value.LiveSessionMaxMinutes));

        await request.Channel.SendEventAsync(LiveInterviewEvent.Ready(interview.CurrentTurn.Id), cancellationToken);

        var conversation = new LiveInterviewConversation(
            interview,
            request.Channel,
            unitOfWork,
            feedbackReports,
            eventOutbox,
            dateTimeProvider,
            options.Value);

        return await conversation.RunAsync(session, timeLimit.Token);
    }

    private async Task<Result<LiveConsulSetup>> BuildSetupAsync(Interview interview, CancellationToken cancellationToken)
    {
        var currentTurn = interview.CurrentTurn;

        var modelRequest = await requestBuilder.BuildAsync(interview, currentTurn, cancellationToken);
        if (modelRequest.IsFailure)
        {
            return Result.Failure<LiveConsulSetup>(modelRequest.Error);
        }

        List<ModelMessage> history = [.. modelRequest.Data.Messages.Select(message => message with { Text = ConsulMarkers.Strip(message.Text) })];
        if (currentTurn.IsAsked)
        {
            history.Add(new ModelMessage(ModelRole.Assistant, currentTurn.Question!));
        }

        return new LiveConsulSetup(modelRequest.Data.SystemPrompt, history, !currentTurn.IsAsked);
    }
}
