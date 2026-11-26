namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Common.Application.Validation;
using Visanion.Modules.Users.Application.Users;
using Visanion.Modules.Users.Application.Users.CreateMyProfile;

public class CreateMyProfileCommandValidatorTests
{
    private static readonly CreateMyProfileCommand Valid = new("Aziz", "Karimov", "UZ", "uz", "Asia/Tashkent");

    private readonly CreateMyProfileCommandValidator _validator = new();

    [Fact]
    public void Validate_AcceptsAValidProfile() => Assert.True(_validator.Validate(Valid).IsValid);

    [Theory]
    [InlineData("XX")]
    [InlineData("uz")]
    [InlineData("UZB")]
    public void Validate_RejectsAnUnknownCountry(string countryCode) =>
        AssertFails(Valid with { CountryCode = countryCode }, ValidationErrors.CountryCode.Code);

    [Theory]
    [InlineData("de")]
    [InlineData("UZ")]
    public void Validate_RejectsAnUnsupportedLocale(string locale) =>
        AssertFails(Valid with { PreferredLocale = locale }, ValidationErrors.LanguageCode.Code);

    [Theory]
    [InlineData("Mars/Olympus")]
    [InlineData("Pacific Standard Time")]
    public void Validate_RejectsATimeZoneThatIsNotIana(string timeZone) =>
        AssertFails(Valid with { TimeZone = timeZone }, ValidationErrors.TimeZone.Code);

    [Fact]
    public void Validate_RejectsAnEmptyFirstName() =>
        Assert.False(_validator.Validate(Valid with { FirstName = string.Empty }).IsValid);

    [Fact]
    public void Validate_RejectsATooLongLastName() =>
        Assert.False(_validator.Validate(Valid with { LastName = new string('a', UserProfileLimits.NameMaxLength + 1) }).IsValid);

    private void AssertFails(CreateMyProfileCommand command, string errorCode)
    {
        var result = _validator.Validate(command);

        Assert.Contains(result.Errors, failure => failure.ErrorCode == errorCode);
    }
}
