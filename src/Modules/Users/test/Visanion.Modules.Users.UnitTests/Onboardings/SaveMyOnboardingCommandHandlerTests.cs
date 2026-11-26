namespace Visanion.Modules.Users.UnitTests.Onboardings;

using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Abstractions.Catalog;
using Visanion.Modules.Users.Application.Onboardings.SaveMyOnboarding;
using Visanion.Modules.Users.Domain.Onboardings;
using Visanion.Modules.Users.Domain.Users;

public class SaveMyOnboardingCommandHandlerTests
{
    private static readonly Guid VisaTypeId = Guid.NewGuid();

    private readonly FakeOnboardingRepository _onboardings = new();
    private readonly FakeUserRepository _users = new();
    private readonly FakeCatalogService _catalog = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();

    public SaveMyOnboardingCommandHandlerTests()
    {
        _users.Add(_currentUser.UserId);
        _catalog.Questions = Result.Success<IReadOnlyList<OnboardingQuestionDefinition>>(
        [
            new("university_name", OnboardingAnswerKind.Text, IsRequired: true),
            new("interview_date", OnboardingAnswerKind.Date, IsRequired: true),
            new("annual_income_usd", OnboardingAnswerKind.Number, IsRequired: false),
            new("travelled_before", OnboardingAnswerKind.YesNo, IsRequired: false)
        ]);
    }

    [Fact]
    public async Task Handle_SavesNormalizedAnswersForTheVisaType()
    {
        var result = await Handle(new()
        {
            ["university_name"] = " MIT ",
            ["interview_date"] = "2027-03-01",
            ["annual_income_usd"] = "12000.50",
            ["travelled_before"] = "True"
        });

        Assert.True(result.IsSuccess);
        var onboarding = Assert.Single(_onboardings.Onboardings);
        Assert.Equal(_currentUser.UserId, onboarding.UserId);
        Assert.Equal(VisaTypeId, onboarding.VisaTypeId);
        Assert.Equal(VisaTypeId, _catalog.RequestedVisaTypeId);
        Assert.Equal("MIT", Answer(onboarding, "university_name"));
        Assert.Equal("true", Answer(onboarding, "travelled_before"));
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_SkipsEmptyOptionalAnswers()
    {
        var result = await Handle(new()
        {
            ["university_name"] = "MIT",
            ["interview_date"] = "2027-03-01",
            ["annual_income_usd"] = " ",
            ["travelled_before"] = null
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(2, Assert.Single(_onboardings.Onboardings).Answers.Count);
    }

    [Fact]
    public async Task Handle_ReplacesTheAnswersOfAnExistingOnboarding()
    {
        var existing = _onboardings.Add(_currentUser.UserId, VisaTypeId, new Dictionary<string, string>
        {
            ["university_name"] = "Harvard",
            ["interview_date"] = "2027-01-10",
            ["travelled_before"] = "false"
        });

        var result = await Handle(new() { ["university_name"] = "MIT", ["interview_date"] = "2027-03-01" });

        Assert.True(result.IsSuccess);
        Assert.Single(_onboardings.Onboardings);
        Assert.Equal("MIT", Answer(existing, "university_name"));
        Assert.DoesNotContain(existing.Answers, answer => answer.QuestionKey == "travelled_before");
        Assert.Equal(_clock.UtcNow, existing.UpdatedOnUtc);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserHasAnOnboarding_CreatesOneForTheSignedInUser()
    {
        var other = _onboardings.Add(Guid.NewGuid(), VisaTypeId, new Dictionary<string, string> { ["university_name"] = "Yale" });

        var result = await Handle(new() { ["university_name"] = "MIT", ["interview_date"] = "2027-03-01" });

        Assert.True(result.IsSuccess);
        Assert.Equal(2, _onboardings.Onboardings.Count);
        Assert.Equal("Yale", Answer(other, "university_name"));
    }

    [Fact]
    public async Task Handle_WhenARequiredAnswerIsMissing_ReportsTheField()
    {
        var result = await Handle(new() { ["university_name"] = "MIT" });

        AssertFieldError(result, "answers.interview_date", OnboardingErrors.AnswerRequired);
    }

    [Fact]
    public async Task Handle_WhenAnAnswerIsForAnUnknownQuestion_ReportsTheField()
    {
        var result = await Handle(new()
        {
            ["university_name"] = "MIT",
            ["interview_date"] = "2027-03-01",
            ["favourite_color"] = "blue"
        });

        AssertFieldError(result, "answers.favourite_color", OnboardingErrors.AnswerUnknown);
    }

    [Theory]
    [InlineData("interview_date", "01.03.2027")]
    [InlineData("annual_income_usd", "twelve thousand")]
    [InlineData("travelled_before", "maybe")]
    public async Task Handle_WhenAnAnswerHasTheWrongFormat_ReportsTheField(string key, string value)
    {
        Dictionary<string, string?> answers = new() { ["university_name"] = "MIT", ["interview_date"] = "2027-03-01" };
        answers[key] = value;

        var result = await Handle(answers);

        AssertFieldError(result, $"answers.{key}", OnboardingErrors.AnswerInvalid);
    }

    [Fact]
    public async Task Handle_WhenTheCatalogRejectsTheVisaType_ReturnsItsError()
    {
        var notFound = Error.NotFound("VisaType.NotFound", "Not found", "Topilmadi", "Не найдено");
        _catalog.Questions = Result.Failure<IReadOnlyList<OnboardingQuestionDefinition>>(notFound);

        var result = await Handle(new() { ["university_name"] = "MIT" });

        Assert.Equal(notFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheProfileIsMissing_ReportsUserNotFound()
    {
        _currentUser.UserId = Guid.NewGuid();

        var result = await Handle(new() { ["university_name"] = "MIT", ["interview_date"] = "2027-03-01" });

        Assert.Equal(UserErrors.NotFound, result.Error);
        Assert.Null(_catalog.RequestedVisaTypeId);
    }

    private static string Answer(Onboarding onboarding, string key) =>
        onboarding.Answers.Single(answer => answer.QuestionKey == key).Value;

    private void AssertFieldError(Result result, string field, Error error)
    {
        var validation = Assert.IsType<ValidationError>(result.Error);
        Assert.Contains(validation.Errors, fieldError => fieldError.Field == field && fieldError.Code == error.Code);
        Assert.Empty(_onboardings.Onboardings);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private Task<Result> Handle(Dictionary<string, string?> answers) =>
        new SaveMyOnboardingCommandHandler(_unitOfWork, _onboardings, _users, _catalog, _currentUser, _clock)
            .Handle(new SaveMyOnboardingCommand(VisaTypeId, answers), default);
}
