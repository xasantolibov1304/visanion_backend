namespace Visanion.Modules.Billing.Domain.BillingAccounts;

using Visanion.Modules.Billing.Domain.Entitlements;
using Visanion.Modules.Billing.Domain.InterviewCharges;
using Visanion.Modules.Billing.Domain.Packages;

public sealed class BillingAccount
{
    private readonly List<Entitlement> _entitlements = [];

    public Guid UserId { get; set; }
    public int TrialInterviewsUsed { get; set; }
    public IReadOnlyCollection<Entitlement> Entitlements => _entitlements;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static BillingAccount Open(Guid userId, DateTime utcNow) =>
        new()
        {
            UserId = userId,
            CreatedOnUtc = utcNow,
            UpdatedOnUtc = utcNow
        };

    public Entitlement Grant(Package package, EntitlementSource source, Guid? grantedByUserId, DateTime utcNow)
    {
        var entitlement = Entitlement.Grant(UserId, package, source, grantedByUserId, utcNow);

        _entitlements.Add(entitlement);
        UpdatedOnUtc = utcNow;

        return entitlement;
    }

    public InterviewCharge Charge(Guid interviewId, int trialInterviews, DateTime utcNow)
    {
        UpdatedOnUtc = utcNow;

        var pass = _entitlements
            .Where(entitlement => entitlement.Kind == PackageKind.TimePass && entitlement.IsActive(utcNow))
            .MaxBy(entitlement => entitlement.ExpiresOnUtc);

        if (pass is not null)
        {
            return InterviewCharge.Create(interviewId, UserId, ChargeKind.TimePass, pass.Id, utcNow);
        }

        if (TrialInterviewsUsed < trialInterviews)
        {
            TrialInterviewsUsed++;
            return InterviewCharge.Create(interviewId, UserId, ChargeKind.Trial, null, utcNow);
        }

        var credits = _entitlements
            .Where(entitlement => entitlement.HasCreditsLeft && entitlement.IsActive(utcNow))
            .MinBy(entitlement => entitlement.ExpiresOnUtc);

        if (credits is null)
        {
            return InterviewCharge.Create(interviewId, UserId, ChargeKind.Uncovered, null, utcNow);
        }

        credits.UseCredit();

        return InterviewCharge.Create(interviewId, UserId, ChargeKind.Credit, credits.Id, utcNow);
    }
}
