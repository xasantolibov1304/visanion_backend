namespace Visanion.Modules.Billing.UnitTests.UsageLimits;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Billing.Application.UsageLimits.UpdateUsageLimits;

public class UpdateUsageLimitsCommandHandlerTests
{
    private readonly FakeUsageLimitRepository _limits = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_SavesTheNewLimits()
    {
        var result = await new UpdateUsageLimitsCommandHandler(_unitOfWork, _limits, _clock)
            .Handle(new UpdateUsageLimitsCommand(2, 3, 4, 20, 5, 2, 7), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, _limits.Current.TrialInterviews);
        Assert.Equal(3, _limits.Current.TrialDocumentUploads);
        Assert.Equal(4, _limits.Current.TrialDocumentChecks);
        Assert.Equal(20, _limits.Current.DocumentUploadsPerDay);
        Assert.Equal(5, _limits.Current.DocumentChecksPerDay);
        Assert.Equal(2, _limits.Current.TrialFeedbackDiscussionsPerInterview);
        Assert.Equal(7, _limits.Current.TrialFeedbackDiscussionMinutes);
        Assert.Equal(_clock.UtcNow, _limits.Current.UpdatedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public void Validator_AcceptsZeroToTurnAFreeAllowanceOff() =>
        Assert.True(new UpdateUsageLimitsCommandValidator().Validate(new UpdateUsageLimitsCommand(0, 0, 0, 0, 0, 0, 0)).IsValid);

    [Theory]
    [InlineData(-1, 1, 1, 10, 3, 1, 5)]
    [InlineData(1, -1, 1, 10, 3, 1, 5)]
    [InlineData(1, 1, 101, 10, 3, 1, 5)]
    [InlineData(1, 1, 1, 1001, 3, 1, 5)]
    [InlineData(1, 1, 1, 10, -3, 1, 5)]
    [InlineData(1, 1, 1, 10, 3, 21, 5)]
    [InlineData(1, 1, 1, 10, 3, 1, 11)]
    [InlineData(1, 1, 1, 10, 3, 1, 0)]
    public void Validator_RejectsOutOfRangeValues(
        int interviews,
        int uploads,
        int checks,
        int uploadsPerDay,
        int checksPerDay,
        int discussions,
        int discussionMinutes) =>
        Assert.False(new UpdateUsageLimitsCommandValidator()
            .Validate(new UpdateUsageLimitsCommand(interviews, uploads, checks, uploadsPerDay, checksPerDay, discussions, discussionMinutes))
            .IsValid);
}
