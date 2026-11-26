namespace Visanion.Modules.Catalog.UnitTests.VisaTypes;

using Visanion.Modules.Catalog.Application.VisaTypes.CreateVisaType;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public class CreateVisaTypeCommandValidatorTests
{
    private readonly CreateVisaTypeCommandValidator _validator = new();

    [Theory]
    [InlineData("F-1")]
    [InlineData("B1/B2")]
    [InlineData("J1")]
    public void Validate_AcceptsAVisaCode(string code) =>
        Assert.True(_validator.Validate(Command(code)).IsValid);

    [Theory]
    [InlineData("f-1")]
    [InlineData("B1//B2")]
    [InlineData("-F1")]
    [InlineData("F 1")]
    public void Validate_RejectsAMalformedVisaCode(string code) =>
        Assert.Contains(_validator.Validate(Command(code)).Errors, failure => failure.ErrorCode == VisaTypeErrors.CodeInvalid.Code);

    private static CreateVisaTypeCommand Command(string code) => new(Guid.NewGuid(), code, TestData.English("Visa"));
}
