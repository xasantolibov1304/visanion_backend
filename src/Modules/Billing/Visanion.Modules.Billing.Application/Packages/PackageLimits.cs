namespace Visanion.Modules.Billing.Application.Packages;

public static class PackageLimits
{
    public const int CodeMaxLength = 32;
    public const string CodePattern = "^[a-z0-9]+(-[a-z0-9]+)*$";
    public const int NameMaxLength = 100;
    public const int CurrencyLength = 3;
    public const long MaxPriceAmount = 100_000_000_000;
    public const int MaxValidityDays = 3650;
    public const int MaxInterviewCredits = 1000;
    public const int MaxDailyInterviewLimit = 50;
    public const int MaxFeedbackDiscussionsPerInterview = 20;
    public const int MaxFeedbackDiscussionMinutes = 10;
}
