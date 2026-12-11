namespace Visanion.Modules.Billing.Application.Packages.GetAllPackages;

using Visanion.Modules.Billing.Domain.Packages;

public sealed record PackageDetailsResponse(
    Guid Id,
    string Code,
    PackageKind Kind,
    long PriceAmount,
    Currency Currency,
    int? InterviewCredits,
    int? DailyInterviewLimit,
    int FeedbackDiscussionsPerInterview,
    int FeedbackDiscussionMinutes,
    int ValidityDays,
    int SortOrder,
    bool IsActive,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc)
{
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
}
