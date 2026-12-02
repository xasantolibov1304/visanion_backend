namespace Visanion.Modules.Interviews.UnitTests.FeedbackReports;

using Visanion.Modules.Interviews.Application.Abstractions.Billing;

public class FeedbackDiscussionAllowanceTests
{
    [Theory]
    [InlineData(3, 0, 3)]
    [InlineData(3, 2, 1)]
    [InlineData(3, 3, 0)]
    [InlineData(1, 4, 0)]
    [InlineData(0, 0, 0)]
    public void SessionsLeft_NeverGoesBelowZero(int perInterview, int started, int left) =>
        Assert.Equal(left, new FeedbackDiscussionAllowance(perInterview, 5).SessionsLeft(started));
}
