namespace Visanion.Modules.Catalog.UnitTests.VisaTypes;

using Visanion.Modules.Catalog.Application.VisaTypes.UpdateVisaType;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public class UpdateVisaTypeCommandValidatorTests
{
    private readonly UpdateVisaTypeCommandValidator _validator = new();

    [Fact]
    public void Validate_AcceptsAnOmittedList() =>
        Assert.True(_validator.Validate(Command(null)).IsValid);

    [Fact]
    public void Validate_AcceptsAnEmptyList() =>
        Assert.True(_validator.Validate(Command([])).IsValid);

    [Fact]
    public void Validate_RejectsAnEmptyRequiredDocumentType()
    {
        var failure = Assert.Single(_validator.Validate(Command([""])).Errors);

        Assert.Equal(VisaTypeErrors.RequiredDocumentTypeUnknown.Code, failure.ErrorCode);
    }

    [Fact]
    public void Validate_RejectsADuplicateRequiredDocumentType()
    {
        var command = Command(["financial-documents", "financial-documents"]);

        var failure = Assert.Single(_validator.Validate(command).Errors);

        Assert.Equal(VisaTypeErrors.RequiredDocumentTypeDuplicate.Code, failure.ErrorCode);
    }

    private static UpdateVisaTypeCommand Command(IReadOnlyCollection<string>? kinds) =>
        new(Guid.NewGuid(), TestData.English("Visa"), IsActive: true, kinds);
}
