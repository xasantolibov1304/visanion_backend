namespace Visanion.Modules.Billing.Application.UsageLimits;

public static class UsageLimitBounds
{
    public const int MaxTrial = 100;
    public const int MaxPerDay = 1000;
    public const int MaxFeedbackDiscussionsPerInterview = Packages.PackageLimits.MaxFeedbackDiscussionsPerInterview;
    public const int MaxFeedbackDiscussionMinutes = Packages.PackageLimits.MaxFeedbackDiscussionMinutes;
}
