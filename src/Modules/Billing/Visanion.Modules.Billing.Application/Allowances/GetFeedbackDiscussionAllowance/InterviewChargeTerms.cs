namespace Visanion.Modules.Billing.Application.Allowances.GetFeedbackDiscussionAllowance;

using Visanion.Modules.Billing.Application.UsageLimits;
using Visanion.Modules.Billing.Domain.InterviewCharges;

internal sealed class InterviewChargeTerms
{
    public ChargeKind Kind { get; init; }
    public int? FeedbackDiscussionsPerInterview { get; init; }
    public int? FeedbackDiscussionMinutes { get; init; }

    public FeedbackDiscussionAllowanceResponse ToAllowance(UsageLimitsResponse limits) =>
        Kind switch
        {
            ChargeKind.Trial => new FeedbackDiscussionAllowanceResponse(
                limits.TrialFeedbackDiscussionsPerInterview,
                limits.TrialFeedbackDiscussionMinutes),
            ChargeKind.Credit or ChargeKind.TimePass => new FeedbackDiscussionAllowanceResponse(
                FeedbackDiscussionsPerInterview ?? 0,
                FeedbackDiscussionMinutes ?? 0),
            _ => FeedbackDiscussionAllowanceResponse.None
        };
}
