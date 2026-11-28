namespace Visanion.Modules.Catalog.UnitTests.VisaTypes;

using Visanion.Modules.Catalog.Domain.VisaTypes;

public class VisaTypeTests
{
    private static readonly DateTime UpdatedOnUtc = TestData.CreatedOnUtc.AddDays(1);

    [Fact]
    public void Create_KeepsEachRequiredDocumentKindOnce()
    {
        var visaType = VisaType.Create(
            Guid.NewGuid(),
            "F-1",
            TestData.English("Student visa"),
            [RequiredDocumentKind.Passport, RequiredDocumentKind.AdmissionLetter, RequiredDocumentKind.Passport],
            TestData.CreatedOnUtc);

        Assert.Equal([RequiredDocumentKind.Passport, RequiredDocumentKind.AdmissionLetter], visaType.RequiredDocumentKinds);
    }

    [Fact]
    public void Create_WithNoKinds_RequiresNoDocuments()
    {
        var visaType = VisaType.Create(Guid.NewGuid(), "B1/B2", TestData.English("Visitor visa"), [], TestData.CreatedOnUtc);

        Assert.Empty(visaType.RequiredDocumentKinds);
    }

    [Fact]
    public void RequireDocuments_ReplacesTheListWithDistinctKinds()
    {
        var visaType = VisaType.Create(
            Guid.NewGuid(),
            "F-1",
            TestData.English("Student visa"),
            [RequiredDocumentKind.Passport],
            TestData.CreatedOnUtc);

        visaType.RequireDocuments(
            [RequiredDocumentKind.FinancialStatement, RequiredDocumentKind.EmploymentLetter, RequiredDocumentKind.FinancialStatement],
            UpdatedOnUtc);

        Assert.Equal([RequiredDocumentKind.FinancialStatement, RequiredDocumentKind.EmploymentLetter], visaType.RequiredDocumentKinds);
        Assert.Equal(UpdatedOnUtc, visaType.UpdatedOnUtc);
    }
}
