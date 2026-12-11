namespace Visanion.Modules.Billing.Application.Packages.GetPackages;

using Visanion.Modules.Billing.Domain.Packages;

public sealed record PackageResponse(
    Guid Id,
    string Code,
    PackageKind Kind,
    string Name,
    long PriceAmount,
    Currency Currency,
    int? InterviewCredits,
    int? DailyInterviewLimit,
    int FeedbackDiscussionsPerInterview,
    int FeedbackDiscussionMinutes,
    int ValidityDays);
