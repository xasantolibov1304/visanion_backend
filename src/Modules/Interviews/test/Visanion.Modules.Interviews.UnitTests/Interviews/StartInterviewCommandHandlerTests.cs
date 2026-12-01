namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.Abstractions.Billing;
using Visanion.Modules.Interviews.Application.Interviews.StartInterview;
using Visanion.Modules.Interviews.Domain.Interviews;

public class StartInterviewCommandHandlerTests
{
    private static readonly StartInterviewCommand Command = new("US", "F-1", "en", "uz", InterviewDifficulty.Hard, InterviewMode.Voice);

    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeUsersService _users = new();
    private readonly FakeCatalogService _catalog = new();
    private readonly FakeBillingService _billing = new();
    private readonly FakeClock _clock = new();

    public StartInterviewCommandHandlerTests()
    {
        _users.AddProfile(_currentUser.UserId);
    }

    [Fact]
    public async Task Handle_StartsAnAiInterviewWithItsFirstTurn()
    {
        var result = await Handler().Handle(Command, default);

        Assert.True(result.IsSuccess);
        var interview = Assert.Single(_interviews.Interviews);
        Assert.Equal(result.Data.InterviewId, interview.Id);
        Assert.Equal(result.Data.TurnId, interview.CurrentTurn.Id);
        Assert.Equal(_currentUser.UserId, interview.UserId);
        Assert.Equal(InterviewerKind.Ai, interview.Interviewer);
        Assert.Equal(TestData.PromptVersionId, interview.PromptVersionId);
        Assert.Equal(2, interview.MinTurns);
        Assert.Equal(5, interview.MaxTurns);
        Assert.Equal(InterviewMode.Voice, interview.Mode);
        Assert.Equal("uz", interview.FeedbackLanguage);
        Assert.Equal(_clock.UtcNow, interview.StartedOnUtc);
        Assert.False(interview.CurrentTurn.IsAsked);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenAiConsentIsMissing_ReportsConsentMissing()
    {
        _users.AddProfile(_currentUser.UserId, hasConsent: false);

        var result = await Handler().Handle(Command, default);

        Assert.Equal(InterviewErrors.ConsentMissing, result.Error);
        Assert.Empty(_interviews.Interviews);
    }

    [Fact]
    public async Task Handle_WhenTheProfileIsMissing_ReportsProfileRequired()
    {
        _currentUser.UserId = Guid.NewGuid();

        var result = await Handler().Handle(Command, default);

        Assert.Equal(InterviewErrors.ProfileRequired, result.Error);
    }

    [Fact]
    public async Task Handle_WhenTheDailyLimitIsReached_ReportsLimitReached()
    {
        _billing.Allowance = new InterviewAllowance(false, 0);

        var result = await Handler().Handle(Command, default);

        Assert.Equal(InterviewErrors.LimitReached, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenAnotherInterviewIsInProgress_ReportsAlreadyInProgress()
    {
        _interviews.AddInProgress(_currentUser.UserId);

        var result = await Handler().Handle(Command, default);

        Assert.Equal(InterviewErrors.AlreadyInProgress, result.Error);
        Assert.Single(_interviews.Interviews);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserHasAnInterviewInProgress_StartsTheInterview()
    {
        _interviews.AddInProgress(Guid.NewGuid());

        var result = await Handler().Handle(Command, default);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_WhenTheVisaTypeHasNoActivePrompt_ReportsVisaTypeUnavailable()
    {
        _catalog.IsVisaTypeAvailable = false;

        var result = await Handler().Handle(Command, default);

        Assert.Equal(InterviewErrors.VisaTypeUnavailable, result.Error);
        Assert.Empty(_interviews.Interviews);
    }

    private StartInterviewCommandHandler Handler() =>
        new(_unitOfWork, _interviews, _currentUser, _users, _catalog, _billing, _clock, TestData.Options(maxTurns: 5, minTurns: 2));
}
