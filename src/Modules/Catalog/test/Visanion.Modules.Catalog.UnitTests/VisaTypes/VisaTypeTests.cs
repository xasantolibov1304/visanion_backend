namespace Visanion.Modules.Catalog.UnitTests.VisaTypes;

using Visanion.Modules.Catalog.Domain.VisaTypes;

public class VisaTypeTests
{
    private static readonly DateTime UpdatedOnUtc = TestData.CreatedOnUtc.AddDays(1);

    [Fact]
    public void Create_KeepsEachRequiredDocumentTypeOnce()
    {
        var visaType = VisaType.Create(
            Guid.NewGuid(),
            "F-1",
            TestData.English("Student visa"),
            ["passport", "i20-form", "passport"],
            TestData.CreatedOnUtc);

        Assert.Equal(["passport", "i20-form"], visaType.RequiredDocumentTypes);
    }

    [Fact]
    public void Create_WithNoKinds_RequiresNoDocuments()
    {
        var visaType = VisaType.Create(Guid.NewGuid(), "B1/B2", TestData.English("Visitor visa"), [], TestData.CreatedOnUtc);

        Assert.Empty(visaType.RequiredDocumentTypes);
    }

    [Fact]
    public void RequireDocuments_ReplacesTheListWithDistinctKinds()
    {
        var visaType = VisaType.Create(
            Guid.NewGuid(),
            "F-1",
            TestData.English("Student visa"),
            ["passport"],
            TestData.CreatedOnUtc);

        visaType.RequireDocuments(
            ["financial-documents", "employment-letter", "financial-documents"],
            UpdatedOnUtc);

        Assert.Equal(["financial-documents", "employment-letter"], visaType.RequiredDocumentTypes);
        Assert.Equal(UpdatedOnUtc, visaType.UpdatedOnUtc);
    }
}
