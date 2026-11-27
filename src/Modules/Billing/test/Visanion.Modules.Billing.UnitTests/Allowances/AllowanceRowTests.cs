namespace Visanion.Modules.Billing.UnitTests.Allowances;

using Visanion.Modules.Billing.Application.Allowances;

public class AllowanceRowTests
{
    [Fact]
    public void ToResponse_WithoutAPass_AddsTheTrialToTheCredits()
    {
        var allowance = new AllowanceRow { TrialInterviewsUsed = 0, CreditsLeft = 4 }.ToResponse(trialInterviews: 1);

        Assert.True(allowance.CanStart);
        Assert.Equal(5, allowance.RemainingInterviews);
        Assert.Equal(1, allowance.TrialInterviewsLeft);
    }

    [Fact]
    public void ToResponse_WhenEverythingIsUsed_CannotStart()
    {
        var allowance = new AllowanceRow { TrialInterviewsUsed = 1, CreditsLeft = 0 }.ToResponse(trialInterviews: 1);

        Assert.False(allowance.CanStart);
        Assert.Equal(0, allowance.RemainingInterviews);
    }

    [Fact]
    public void ToResponse_WithAPass_CountsOnlyWhatIsLeftToday()
    {
        var allowance = new AllowanceRow { CreditsLeft = 10, PassDailyLimit = 3, PassUsedToday = 3 }.ToResponse(trialInterviews: 1);

        Assert.False(allowance.CanStart);
        Assert.Equal(0, allowance.RemainingInterviews);
        Assert.Equal(10, allowance.CreditsLeft);
    }
}
