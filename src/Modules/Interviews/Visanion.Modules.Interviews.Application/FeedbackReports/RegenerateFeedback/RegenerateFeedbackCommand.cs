namespace Visanion.Modules.Interviews.Application.FeedbackReports.RegenerateFeedback;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record RegenerateFeedbackCommand(Guid InterviewId) : ICommand<Guid>;

internal sealed class RegenerateFeedbackCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository interviews,
    IFeedbackReportRepository feedbackReports,
    ICurrentUser currentUser,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<RegenerateFeedbackCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RegenerateFeedbackCommand request, CancellationToken cancellationToken)
    {
        var interview = await interviews.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null)
        {
            return Result.Failure<Guid>(InterviewErrors.NotFound);
        }

        var canRegenerate = await EnsureCanRegenerateAsync(interview, cancellationToken);
        if (canRegenerate.IsFailure)
        {
            return Result.Failure<Guid>(canRegenerate.Error);
        }

        var utcNow = dateTimeProvider.UtcNow;
        var report = FeedbackReport.Request(interview, utcNow, currentUser.UserId);

        feedbackReports.Insert(report);
        eventOutbox.Add(InterviewIntegrationEvents.FeedbackRequested(interview.Id, interview.UserId, utcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return report.Id;
    }

    private async Task<Result> EnsureCanRegenerateAsync(Interview interview, CancellationToken cancellationToken)
    {
        if (interview.IsInProgress)
        {
            return Result.Failure(FeedbackReportErrors.InterviewNotFinished);
        }

        if (interview.AnsweredTurns.Count == 0)
        {
            return Result.Failure(FeedbackReportErrors.NoAnswers);
        }

        var pending = await feedbackReports.GetPendingByInterviewIdAsync(interview.Id, cancellationToken);

        return pending is null ? Result.Success() : Result.Failure(FeedbackReportErrors.AlreadyPending);
    }
}
