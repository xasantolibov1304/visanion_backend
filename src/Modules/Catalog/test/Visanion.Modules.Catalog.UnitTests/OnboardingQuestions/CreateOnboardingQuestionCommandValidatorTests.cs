namespace Visanion.Modules.Catalog.UnitTests.OnboardingQuestions;

using Visanion.Modules.Catalog.Application.OnboardingQuestions.CreateOnboardingQuestion;
using Visanion.Modules.Catalog.Domain.OnboardingQuestions;

public class CreateOnboardingQuestionCommandValidatorTests
{
    private readonly CreateOnboardingQuestionCommandValidator _validator = new();

    [Theory]
    [InlineData("university_name")]
    [InlineData("i20_issued")]
    public void Validate_AcceptsAKey(string key) => Assert.True(_validator.Validate(Command(key)).IsValid);

    [Theory]
    [InlineData("University")]
    [InlineData("1st_trip")]
    [InlineData("interview-date")]
    public void Validate_RejectsAMalformedKey(string key) =>
        Assert.Contains(_validator.Validate(Command(key)).Errors, failure => failure.ErrorCode == OnboardingQuestionErrors.KeyInvalid.Code);

    [Fact]
    public void Validate_RejectsAnUnknownAnswerType() =>
        Assert.False(_validator.Validate(Command("sponsor") with { AnswerType = (OnboardingAnswerType)99 }).IsValid);

    private static CreateOnboardingQuestionCommand Command(string key) =>
        new(Guid.NewGuid(), key, OnboardingAnswerType.Text, IsRequired: false, SortOrder: 0, TestData.English("Question"));
}
