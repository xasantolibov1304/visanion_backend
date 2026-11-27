namespace Visanion.Modules.Interviews.Application.FeedbackReports.RetryMyFeedback;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Domain.FeedbackReports;

public sealed record RetryMyFeedbackCommand(Guid InterviewId) : ICommand;

internal sealed class RetryMyFeedbackCommandHandler(
    IUnitOfWork unitOfWork,
    IFeedbackReportRepository feedbackReports,
    ICurrentUser currentUser,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<RetryMyFeedbackCommand>
{
    public async Task<Result> Handle(RetryMyFeedbackCommand request, CancellationToken cancellationToken)
    {
        var report = await feedbackReports.GetLatestByInterviewIdAsync(request.InterviewId, cancellationToken);
        if (report is null || !report.IsOwnedBy(currentUser.UserId))
        {
            return Result.Failure(FeedbackReportErrors.NotFound);
        }

        var retried = report.Retry();
        if (retried.IsFailure)
        {
            return retried;
        }

        eventOutbox.Add(InterviewIntegrationEvents.FeedbackRequested(report.InterviewId, report.UserId, dateTimeProvider.UtcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
