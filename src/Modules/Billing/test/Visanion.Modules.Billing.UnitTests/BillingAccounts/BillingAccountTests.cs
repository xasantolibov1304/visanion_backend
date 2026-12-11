namespace Visanion.Modules.Billing.UnitTests.BillingAccounts;

using Visanion.Modules.Billing.Domain.BillingAccounts;
using Visanion.Modules.Billing.Domain.Entitlements;
using Visanion.Modules.Billing.Domain.InterviewCharges;
using Visanion.Modules.Billing.Domain.Packages;

public class BillingAccountTests
{
    private readonly BillingAccount _account = BillingAccount.Open(Guid.NewGuid(), TestData.Now);

    [Fact]
    public void Charge_UsesTheTrialFirst()
    {
        var credits = _account.Grant(TestData.Credits(), EntitlementSource.Admin, null, TestData.Now);

        var charge = _account.Charge(Guid.NewGuid(), trialInterviews: 1, TestData.Now);

        Assert.Equal(ChargeKind.Trial, charge.Kind);
        Assert.Equal(1, _account.TrialInterviewsUsed);
        Assert.Equal(0, credits.CreditsUsed);
    }

    [Fact]
    public void Charge_AfterTheTrial_UsesTheCreditsThatExpireFirst()
    {
        var later = _account.Grant(TestData.Credits(validityDays: 90), EntitlementSource.Admin, null, TestData.Now);
        var sooner = _account.Grant(TestData.Credits(validityDays: 30), EntitlementSource.Admin, null, TestData.Now);

        var charge = _account.Charge(Guid.NewGuid(), trialInterviews: 0, TestData.Now);

        Assert.Equal(ChargeKind.Credit, charge.Kind);
        Assert.Equal(sooner.Id, charge.EntitlementId);
        Assert.Equal(1, sooner.CreditsUsed);
        Assert.Equal(0, later.CreditsUsed);
    }

    [Fact]
    public void Charge_WithAnActivePass_KeepsTheTrialAndCredits()
    {
        var credits = _account.Grant(TestData.Credits(), EntitlementSource.Admin, null, TestData.Now);
        var pass = _account.Grant(TestData.TimePass(), EntitlementSource.Admin, null, TestData.Now);

        var charge = _account.Charge(Guid.NewGuid(), trialInterviews: 1, TestData.Now);

        Assert.Equal(ChargeKind.TimePass, charge.Kind);
        Assert.Equal(pass.Id, charge.EntitlementId);
        Assert.Equal(0, _account.TrialInterviewsUsed);
        Assert.Equal(0, credits.CreditsUsed);
    }

    [Fact]
    public void Charge_IgnoresExpiredAndUsedUpEntitlements()
    {
        _account.Grant(TestData.TimePass(validityDays: 1), EntitlementSource.Admin, null, TestData.Now);
        var usedUp = _account.Grant(TestData.Credits(credits: 1), EntitlementSource.Admin, null, TestData.Now);
        _account.Charge(Guid.NewGuid(), trialInterviews: 0, TestData.Now.AddDays(2));

        var charge = _account.Charge(Guid.NewGuid(), trialInterviews: 0, TestData.Now.AddDays(2));

        Assert.Equal(1, usedUp.CreditsUsed);
        Assert.Equal(ChargeKind.Uncovered, charge.Kind);
        Assert.Null(charge.EntitlementId);
    }

    [Fact]
    public void Grant_CopiesThePackageTermsSoLaterEditsDoNotChangeIt()
    {
        var package = TestData.Credits(credits: 10, validityDays: 60);
        var adminId = Guid.NewGuid();

        var entitlement = _account.Grant(package, EntitlementSource.Admin, adminId, TestData.Now);
        package.Change(1, Currency.UZS, 99, null, 9, 9, 1, 0, TestData.Now);

        Assert.Equal(10, entitlement.CreditsTotal);
        Assert.Equal(2, entitlement.FeedbackDiscussionsPerInterview);
        Assert.Equal(5, entitlement.FeedbackDiscussionMinutes);
        Assert.Equal(TestData.Now.AddDays(60), entitlement.ExpiresOnUtc);
        Assert.Equal(adminId, entitlement.GrantedByUserId);
    }
}
