namespace Visanion.Modules.Billing.Application.Allowances;

public sealed record FeedbackDiscussionAllowanceResponse(int SessionsPerInterview, int SessionMinutes)
{
    public static readonly FeedbackDiscussionAllowanceResponse None = new(0, 0);
}
