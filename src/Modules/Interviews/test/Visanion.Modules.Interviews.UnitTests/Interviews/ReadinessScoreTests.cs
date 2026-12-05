namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Modules.Interviews.Application.Interviews.GetMyReadiness;

public class ReadinessScoreTests
{
    private const int RequiredInterviews = 3;

    [Fact]
    public void Calculate_WithoutFeedback_IsZero()
    {
        var readiness = ReadinessScore.Calculate([], RequiredInterviews);

        Assert.Equal(0, readiness.Percent);
        Assert.Equal(0, readiness.CountedInterviews);
        Assert.Null(readiness.AverageScore);
        Assert.Null(readiness.LatestScore);
    }

    [Fact]
    public void Calculate_AfterOneInterview_CountsOnlyAThirdOfTheScore()
    {
        var readiness = ReadinessScore.Calculate([90], RequiredInterviews);

        Assert.Equal(30, readiness.Percent);
        Assert.Equal(90, readiness.AverageScore);
    }

    [Fact]
    public void Calculate_GrowsWithEveryInterviewUntilTheRequiredNumber()
    {
        var first = ReadinessScore.Calculate([90], RequiredInterviews);
        var second = ReadinessScore.Calculate([90, 90], RequiredInterviews);
        var third = ReadinessScore.Calculate([90, 90, 90], RequiredInterviews);
        var fourth = ReadinessScore.Calculate([90, 90, 90, 90], RequiredInterviews);

        Assert.Equal([30, 60, 90, 90], [first.Percent, second.Percent, third.Percent, fourth.Percent]);
    }

    [Fact]
    public void Calculate_WeighsRecentInterviewsMore()
    {
        var improving = ReadinessScore.Calculate([90, 60, 30], RequiredInterviews);
        var declining = ReadinessScore.Calculate([30, 60, 90], RequiredInterviews);

        Assert.Equal(70, improving.Percent);
        Assert.Equal(50, declining.Percent);
        Assert.Equal(90, improving.LatestScore);
    }

    [Fact]
    public void Calculate_NeverExceedsOneHundred()
    {
        var readiness = ReadinessScore.Calculate([100, 100, 100, 100, 100], RequiredInterviews);

        Assert.Equal(100, readiness.Percent);
        Assert.Equal(5, readiness.CountedInterviews);
    }

    [Fact]
    public void Calculate_WithInvalidRequiredNumber_TreatsItAsOne()
    {
        var readiness = ReadinessScore.Calculate([80], 0);

        Assert.Equal(80, readiness.Percent);
        Assert.Equal(1, readiness.RequiredInterviews);
    }
}
