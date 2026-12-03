namespace Visanion.Modules.Billing.Domain.Entitlements;

using Visanion.Modules.Billing.Domain.Packages;

public sealed class Entitlement
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid PackageId { get; set; }
    public PackageKind Kind { get; set; }
    public EntitlementSource Source { get; set; }
    public int? CreditsTotal { get; set; }
    public int CreditsUsed { get; set; }
    public int? DailyInterviewLimit { get; set; }
    public int FeedbackDiscussionsPerInterview { get; set; }
    public int FeedbackDiscussionMinutes { get; set; }
    public Guid? GrantedByUserId { get; set; }
    public DateTime GrantedOnUtc { get; set; }
    public DateTime ExpiresOnUtc { get; set; }

    public bool HasCreditsLeft => Kind == PackageKind.Credits && CreditsUsed < CreditsTotal;

    public static Entitlement Grant(
        Guid userId,
        Package package,
        EntitlementSource source,
        Guid? grantedByUserId,
        DateTime utcNow) =>
        new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            PackageId = package.Id,
            Kind = package.Kind,
            Source = source,
            CreditsTotal = package.InterviewCredits,
            DailyInterviewLimit = package.DailyInterviewLimit,
            FeedbackDiscussionsPerInterview = package.FeedbackDiscussionsPerInterview,
            FeedbackDiscussionMinutes = package.FeedbackDiscussionMinutes,
            GrantedByUserId = grantedByUserId,
            GrantedOnUtc = utcNow,
            ExpiresOnUtc = utcNow.AddDays(package.ValidityDays)
        };

    public bool IsActive(DateTime utcNow) => utcNow < ExpiresOnUtc;

    internal void UseCredit() => CreditsUsed++;
}
