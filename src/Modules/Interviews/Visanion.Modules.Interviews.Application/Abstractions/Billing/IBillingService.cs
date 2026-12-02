namespace Visanion.Modules.Interviews.Application.Abstractions.Billing;

using Visanion.Common.Domain;

public interface IBillingService
{
    Task<Result<InterviewAllowance>> GetInterviewAllowanceAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Result<FeedbackDiscussionAllowance>> GetFeedbackDiscussionAllowanceAsync(
        Guid userId,
        Guid interviewId,
        CancellationToken cancellationToken = default);
}

public sealed record InterviewAllowance(bool CanStart, int RemainingInterviews);

public sealed record FeedbackDiscussionAllowance(int SessionsPerInterview, int SessionMinutes)
{
    public static readonly FeedbackDiscussionAllowance None = new(0, 0);

    public int SessionsLeft(int sessionsStarted) => Math.Max(SessionsPerInterview - sessionsStarted, 0);
}
