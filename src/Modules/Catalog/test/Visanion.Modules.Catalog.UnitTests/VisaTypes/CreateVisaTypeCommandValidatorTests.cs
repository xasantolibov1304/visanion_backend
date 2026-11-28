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

    [Fact]
    public void Validate_AcceptsEveryRequiredDocumentKind() =>
        Assert.True(_validator.Validate(Command("F-1") with { RequiredDocumentKinds = Enum.GetValues<RequiredDocumentKind>() }).IsValid);

    [Fact]
    public void Validate_RejectsAnUnknownRequiredDocumentKind()
    {
        var result = _validator.Validate(Command("F-1") with { RequiredDocumentKinds = [(RequiredDocumentKind)6] });

        var failure = Assert.Single(result.Errors);
        Assert.Equal(VisaTypeErrors.RequiredDocumentKindInvalid.Code, failure.ErrorCode);
        Assert.Equal(nameof(CreateVisaTypeCommand.RequiredDocumentKinds), failure.PropertyName);
    }

    [Fact]
    public void Validate_RejectsADuplicateRequiredDocumentKind()
    {
        var result = _validator.Validate(
            Command("F-1") with { RequiredDocumentKinds = [RequiredDocumentKind.Passport, RequiredDocumentKind.Passport] });

        var failure = Assert.Single(result.Errors);
        Assert.Equal(VisaTypeErrors.RequiredDocumentKindDuplicate.Code, failure.ErrorCode);
    }

    private static CreateVisaTypeCommand Command(string code) => new(Guid.NewGuid(), code, TestData.English("Visa"), []);
}
