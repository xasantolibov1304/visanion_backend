namespace Visanion.Modules.Billing.Presentation.Packages.Requests;

using Visanion.Modules.Billing.Domain.Packages;

internal sealed record CreatePackageRequest
{
    public string Code { get; init; } = string.Empty;
    public PackageKind Kind { get; init; }
    public long PriceAmount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public int? InterviewCredits { get; init; }
    public int? DailyInterviewLimit { get; init; }
    public int FeedbackDiscussionsPerInterview { get; init; }
    public int FeedbackDiscussionMinutes { get; init; }
    public int ValidityDays { get; init; }
    public int SortOrder { get; init; }
    public Dictionary<string, string> Names { get; init; } = [];
}
