namespace Visanion.Modules.Billing.Application.Packages;

public interface IPackageTerms
{
    long PriceAmount { get; }
    string Currency { get; }
    int? InterviewCredits { get; }
    int? DailyInterviewLimit { get; }
    int FeedbackDiscussionsPerInterview { get; }
    int FeedbackDiscussionMinutes { get; }
    int ValidityDays { get; }
    int SortOrder { get; }
    IReadOnlyDictionary<string, string> Names { get; }
}
