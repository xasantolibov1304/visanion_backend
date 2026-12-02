namespace Visanion.Modules.Billing.Presentation.Packages.Requests;

internal sealed record UpdatePackageRequest
{
    public long PriceAmount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public int? InterviewCredits { get; init; }
    public int? DailyInterviewLimit { get; init; }
    public int FeedbackDiscussionsPerInterview { get; init; }
    public int FeedbackDiscussionMinutes { get; init; }
    public int ValidityDays { get; init; }
    public int SortOrder { get; init; }
    public bool IsActive { get; init; }
    public Dictionary<string, string> Names { get; init; } = [];
}
