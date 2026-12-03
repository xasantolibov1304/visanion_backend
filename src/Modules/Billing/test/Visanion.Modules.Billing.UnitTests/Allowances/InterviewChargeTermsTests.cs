namespace Visanion.Modules.Billing.UnitTests.Allowances;

using Visanion.Modules.Billing.Application.Allowances.GetFeedbackDiscussionAllowance;
using Visanion.Modules.Billing.Application.UsageLimits;
using Visanion.Modules.Billing.Domain.InterviewCharges;

public class InterviewChargeTermsTests
{
    private static readonly UsageLimitsResponse Limits = new(1, 1, 1, 10, 3, 1, 4, DateTime.UnixEpoch);

    [Fact]
    public void ToAllowance_ForATrialInterview_UsesTheTrialLimits()
    {
        var allowance = new InterviewChargeTerms { Kind = ChargeKind.Trial }.ToAllowance(Limits);

        Assert.Equal(1, allowance.SessionsPerInterview);
        Assert.Equal(4, allowance.SessionMinutes);
    }

    [Theory]
    [InlineData(ChargeKind.Credit)]
    [InlineData(ChargeKind.TimePass)]
    public void ToAllowance_ForAPaidInterview_UsesTheTermsOfThePackageThatPaid(ChargeKind kind)
    {
        var terms = new InterviewChargeTerms { Kind = kind, FeedbackDiscussionsPerInterview = 3, FeedbackDiscussionMinutes = 8 };

        var allowance = terms.ToAllowance(Limits);

        Assert.Equal(3, allowance.SessionsPerInterview);
        Assert.Equal(8, allowance.SessionMinutes);
    }

    [Fact]
    public void ToAllowance_ForAnUncoveredInterview_AllowsNoDiscussion()
    {
        var allowance = new InterviewChargeTerms { Kind = ChargeKind.Uncovered }.ToAllowance(Limits);

        Assert.Equal(0, allowance.SessionsPerInterview);
    }
}
