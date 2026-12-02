namespace Visanion.Modules.Interviews.Application.FeedbackReports.DiscussMyFeedback;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Billing;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record DiscussMyFeedbackCommand(Guid InterviewId, IFeedbackDiscussionChannel Channel) : ICommand;

internal sealed class DiscussMyFeedbackCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository interviews,
    IFeedbackReportRepository feedbackReports,
    ICurrentUser currentUser,
    IBillingService billingService,
    FeedbackDiscussionSetupBuilder setupBuilder,
    ILiveConsul liveConsul,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider,
    IOptions<InterviewOptions> options) : ICommandHandler<DiscussMyFeedbackCommand>
{
    public async Task<Result> Handle(DiscussMyFeedbackCommand request, CancellationToken cancellationToken)
    {
        var interview = await interviews.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null || !interview.IsOwnedBy(currentUser.UserId))
        {
            return Result.Failure(InterviewErrors.NotFound);
        }

        var report = await feedbackReports.GetLatestByInterviewIdAsync(interview.Id, cancellationToken);
        if (report is null)
        {
            return Result.Failure(FeedbackReportErrors.NotFound);
        }

        if (!report.IsReady)
        {
            return Result.Failure(FeedbackReportErrors.NotReady);
        }

        var allowance = await billingService.GetFeedbackDiscussionAllowanceAsync(
            interview.UserId,
            interview.Id,
            cancellationToken);

        if (allowance.IsFailure)
        {
            return allowance;
        }

        var started = interview.StartFeedbackDiscussion(allowance.Data.SessionsPerInterview);
        if (started.IsFailure)
        {
            return started;
        }

        var setup = await setupBuilder.BuildAsync(interview, report, cancellationToken);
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

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var sessionMinutes = allowance.Data.SessionMinutes;
        using var timeLimit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeLimit.CancelAfter(TimeSpan.FromMinutes(sessionMinutes));

        await request.Channel.SendEventAsync(
            FeedbackDiscussionEvent.Ready(
                report.Id,
                allowance.Data.SessionsLeft(interview.FeedbackDiscussionsStarted),
                sessionMinutes),
            cancellationToken);

        using var conversation = new FeedbackDiscussionConversation(
            interview,
            request.Channel,
            unitOfWork,
            eventOutbox,
            dateTimeProvider,
            TimeSpan.FromSeconds(options.Value.FeedbackDiscussionSilenceSeconds));

        return await conversation.RunAsync(session, timeLimit.Token);
    }
}
