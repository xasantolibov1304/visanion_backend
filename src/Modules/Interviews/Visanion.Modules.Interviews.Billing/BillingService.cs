namespace Visanion.Modules.Interviews.Billing;

using MediatR;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Allowances.GetFeedbackDiscussionAllowance;
using Visanion.Modules.Billing.Application.Allowances.GetInterviewAllowance;
using Visanion.Modules.Interviews.Application.Abstractions.Billing;

public sealed class BillingService(ISender sender) : IBillingService
{
    public async Task<Result<InterviewAllowance>> GetInterviewAllowanceAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var allowance = await sender.Send(new GetInterviewAllowanceQuery(userId), cancellationToken);

        return allowance.IsSuccess
            ? new InterviewAllowance(allowance.Data.CanStart, allowance.Data.RemainingInterviews)
            : Result.Failure<InterviewAllowance>(allowance.Error);
    }

    public async Task<Result<FeedbackDiscussionAllowance>> GetFeedbackDiscussionAllowanceAsync(
        Guid userId,
        Guid interviewId,
        CancellationToken cancellationToken = default)
    {
        var allowance = await sender.Send(new GetFeedbackDiscussionAllowanceQuery(userId, interviewId), cancellationToken);

        return allowance.IsSuccess
            ? new FeedbackDiscussionAllowance(allowance.Data.SessionsPerInterview, allowance.Data.SessionMinutes)
            : Result.Failure<FeedbackDiscussionAllowance>(allowance.Error);
    }
}
