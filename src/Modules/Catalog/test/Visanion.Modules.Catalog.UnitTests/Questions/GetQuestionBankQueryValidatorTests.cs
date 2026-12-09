namespace Visanion.Modules.Catalog.UnitTests.Questions;

using Visanion.Common.Application.Localization;
using Visanion.Modules.Catalog.Application.Questions.GetQuestionBank;

public class GetQuestionBankQueryValidatorTests
{
    private readonly GetQuestionBankQueryValidator _validator = new();

    [Theory]
    [InlineData(Locales.English)]
    [InlineData(Locales.Uzbek)]
    [InlineData(Locales.Russian)]
    public void Validate_AcceptsASupportedLocale(string locale) =>
        Assert.True(_validator.Validate(new GetQuestionBankQuery(Guid.NewGuid(), locale)).IsValid);

    [Theory]
    [InlineData("de")]
    [InlineData("EN")]
    [InlineData("")]
    public void Validate_RejectsAnUnsupportedLocale(string locale)
    {
        var result = _validator.Validate(new GetQuestionBankQuery(Guid.NewGuid(), locale));

        Assert.Contains(result.Errors, failure => failure.PropertyName == nameof(GetQuestionBankQuery.Locale));
    }

    [Fact]
    public void Validate_RejectsAnEmptyVisaTypeId()
    {
        var result = _validator.Validate(new GetQuestionBankQuery(Guid.Empty, Locales.English));

        var failure = Assert.Single(result.Errors);
        Assert.Equal(nameof(GetQuestionBankQuery.VisaTypeId), failure.PropertyName);
    }
}
