namespace Visanion.Modules.Catalog.UnitTests.Countries;

using Visanion.Common.Application.Validation;
using Visanion.Modules.Catalog.Application.Countries;
using Visanion.Modules.Catalog.Application.Countries.CreateCountry;
using Visanion.Modules.Catalog.Application.Translations;

public class CreateCountryCommandValidatorTests
{
    private readonly CreateCountryCommandValidator _validator = new();

    [Fact]
    public void Validate_AcceptsACountryWithAnEnglishName() =>
        Assert.True(_validator.Validate(Command(new() { ["en"] = "Japan", ["uz"] = "Yaponiya" })).IsValid);

    [Fact]
    public void Validate_RejectsALowerCaseCode() =>
        AssertFails(new CreateCountryCommand("jp", TestData.English("Japan")), ValidationErrors.CountryCode.Code);

    [Fact]
    public void Validate_RequiresAnEnglishName() =>
        AssertFails(Command(new() { ["uz"] = "Yaponiya" }), TranslationErrors.EnglishMissing.Code);

    [Fact]
    public void Validate_RejectsAnUnsupportedLocale() =>
        AssertFails(Command(new() { ["en"] = "Japan", ["de"] = "Japan" }), ValidationErrors.LanguageCode.Code);

    [Fact]
    public void Validate_RejectsAnEmptyTranslation() =>
        AssertFails(Command(new() { ["en"] = "Japan", ["ru"] = "  " }), TranslationErrors.TextEmpty.Code);

    [Fact]
    public void Validate_RejectsATooLongName() =>
        AssertFails(
            Command(new() { ["en"] = new string('a', CountryLimits.NameMaxLength + 1) }),
            TranslationErrors.TextTooLong.Code);

    private static CreateCountryCommand Command(Dictionary<string, string> names) => new("JP", names);

    private void AssertFails(CreateCountryCommand command, string errorCode)
    {
        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, failure => failure.ErrorCode == errorCode);
    }
}
