namespace Visanion.Modules.Users.UnitTests.UserOnboardings;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.UserOnboardings.SaveMyOnboarding;
using Visanion.Modules.Users.Domain.UserOnboardings;
using Visanion.Modules.Users.Domain.Users;

public class SaveMyOnboardingCommandHandlerTests
{
    private static readonly Guid F1 = Guid.NewGuid();

    private static readonly SaveMyOnboardingCommand Command = new()
    {
        VisaTypeId = F1,
        Ds160Status = Ds160Status.Submitted,
        InterviewBooking = InterviewBooking.Scheduled,
        InterviewDate = new DateOnly(2026, 2, 10),
        ReadyDocuments = [ReadyDocument.I20, ReadyDocument.FinancialDocuments, ReadyDocument.I20],
        PreviousVisaOutcome = PreviousVisaOutcome.Refused,
        RefusalCount = 1,
        LastRefusedOn = new DateOnly(2025, 6, 1),
        EnglishLevel = EnglishLevel.Intermediate,
        Concerns = [InterviewConcern.FinancialQuestions, InterviewConcern.Nervousness]
    };

    private readonly FakeUserOnboardingRepository _onboardings = new();
    private readonly FakeUserRepository _users = new();
    private readonly FakeCatalogService _catalog = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();

    public SaveMyOnboardingCommandHandlerTests()
    {
        _users.Add(_currentUser.UserId);
        _catalog.ActiveVisaTypeIds.Add(F1);
    }

    [Fact]
    public async Task Handle_SavesTheOnboardingForTheSignedInUser()
    {
        var result = await Handler().Handle(Command, default);

        Assert.True(result.IsSuccess);
        var onboarding = Assert.Single(_onboardings.Onboardings);
        Assert.Equal(_currentUser.UserId, onboarding.UserId);
        Assert.Equal(F1, onboarding.VisaTypeId);
        Assert.Equal(new DateOnly(2026, 2, 10), onboarding.InterviewDate);
        Assert.Equal([ReadyDocument.I20, ReadyDocument.FinancialDocuments], onboarding.ReadyDocuments);
        Assert.Equal(1, onboarding.RefusalCount);
        Assert.Equal(2, onboarding.Concerns.Count);
        Assert.Equal(_clock.UtcNow, onboarding.CompletedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_UpdatesAnExistingOnboarding()
    {
        var existing = _onboardings.Add(_currentUser.UserId, Guid.NewGuid());

        var result = await Handler().Handle(Command with { EnglishLevel = EnglishLevel.Fluent }, default);

        Assert.True(result.IsSuccess);
        Assert.Single(_onboardings.Onboardings);
        Assert.Equal(F1, existing.VisaTypeId);
        Assert.Equal(EnglishLevel.Fluent, existing.EnglishLevel);
        Assert.Equal(_clock.UtcNow, existing.UpdatedOnUtc);
    }

    [Fact]
    public async Task Handle_WhenDs160IsNotSubmitted_DropsTheInterviewBooking()
    {
        await Handler().Handle(Command with { Ds160Status = Ds160Status.InProgress }, default);

        var onboarding = Assert.Single(_onboardings.Onboardings);
        Assert.Null(onboarding.InterviewBooking);
        Assert.Null(onboarding.InterviewDate);
    }

    [Fact]
    public async Task Handle_WhenTheInterviewHasNoDate_DropsTheDate()
    {
        await Handler().Handle(Command with { InterviewBooking = InterviewBooking.RegisteredWithoutDate }, default);

        Assert.Null(Assert.Single(_onboardings.Onboardings).InterviewDate);
    }

    [Fact]
    public async Task Handle_WhenTheVisaWasNeverRefused_DropsTheRefusalDetails()
    {
        await Handler().Handle(Command with { PreviousVisaOutcome = PreviousVisaOutcome.Issued }, default);

        var onboarding = Assert.Single(_onboardings.Onboardings);
        Assert.Null(onboarding.RefusalCount);
        Assert.Null(onboarding.LastRefusedOn);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserHasAnOnboarding_LeavesItAlone()
    {
        var other = _onboardings.Add(Guid.NewGuid(), Guid.NewGuid());
        var otherVisaTypeId = other.VisaTypeId;

        await Handler().Handle(Command, default);

        Assert.Equal(2, _onboardings.Onboardings.Count);
        Assert.Equal(otherVisaTypeId, other.VisaTypeId);
    }

    [Fact]
    public async Task Handle_WhenTheVisaTypeIsNotActive_ReportsVisaTypeNotFound()
    {
        var result = await Handler().Handle(Command with { VisaTypeId = Guid.NewGuid() }, default);

        Assert.Equal(UserOnboardingErrors.VisaTypeNotFound, result.Error);
        Assert.Empty(_onboardings.Onboardings);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheProfileIsMissing_ReportsUserNotFound()
    {
        _currentUser.UserId = Guid.NewGuid();

        var result = await Handler().Handle(Command, default);

        Assert.Equal(UserErrors.NotFound, result.Error);
        Assert.Empty(_onboardings.Onboardings);
    }

    private SaveMyOnboardingCommandHandler Handler() =>
        new(_unitOfWork, _onboardings, _users, _catalog, _currentUser, _clock);
}
