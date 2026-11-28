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
    public void Validate_RejectsAnUnknownRequiredDocumentKind()
    {
        var failure = Assert.Single(_validator.Validate(Command([(RequiredDocumentKind)99])).Errors);

        Assert.Equal(VisaTypeErrors.RequiredDocumentKindInvalid.Code, failure.ErrorCode);
    }

    [Fact]
    public void Validate_RejectsADuplicateRequiredDocumentKind()
    {
        var command = Command([RequiredDocumentKind.FinancialStatement, RequiredDocumentKind.FinancialStatement]);

        var failure = Assert.Single(_validator.Validate(command).Errors);

        Assert.Equal(VisaTypeErrors.RequiredDocumentKindDuplicate.Code, failure.ErrorCode);
    }

    private static UpdateVisaTypeCommand Command(IReadOnlyCollection<RequiredDocumentKind>? kinds) =>
        new(Guid.NewGuid(), TestData.English("Visa"), IsActive: true, kinds);
}
