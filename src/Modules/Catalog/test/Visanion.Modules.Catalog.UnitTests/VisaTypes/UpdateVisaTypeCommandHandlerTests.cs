namespace Visanion.Modules.Catalog.UnitTests.VisaTypes;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.VisaTypes.UpdateVisaType;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public class UpdateVisaTypeCommandHandlerTests
{
    private readonly FakeVisaTypeRepository _visaTypes = new();
    private readonly FakeDocumentTypeRepository _documentTypes = new("passport", "i20-form", "financial-documents", "employment-letter");
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_ReplacesTheRequiredDocumentTypes()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");
        visaType.RequireDocuments(["passport"], TestData.CreatedOnUtc);

        var result = await Handler().Handle(
            Command(visaType.Id, ["i20-form", "financial-documents"]),
            default);

        Assert.True(result.IsSuccess);
        Assert.Equal(["i20-form", "financial-documents"], visaType.RequiredDocumentTypes);
        Assert.Equal(_clock.UtcNow, visaType.UpdatedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheListIsOmitted_KeepsTheRequiredDocumentTypes()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");
        visaType.RequireDocuments(["passport"], TestData.CreatedOnUtc);

        var result = await Handler().Handle(Command(visaType.Id, null), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(["passport"], visaType.RequiredDocumentTypes);
    }

    [Fact]
    public async Task Handle_WhenTheListIsEmpty_ClearsTheRequiredDocumentTypes()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");
        visaType.RequireDocuments(["passport"], TestData.CreatedOnUtc);

        var result = await Handler().Handle(Command(visaType.Id, []), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(visaType.RequiredDocumentTypes);
    }

    [Fact]
    public async Task Handle_WhenTheVisaTypeIsMissing_ReportsNotFound()
    {
        var result = await Handler().Handle(Command(Guid.NewGuid(), []), default);

        Assert.Equal(VisaTypeErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenARequiredDocumentTypeIsNotInTheCatalog_KeepsTheList()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");
        visaType.RequireDocuments(["passport"], TestData.CreatedOnUtc);

        var result = await Handler().Handle(Command(visaType.Id, ["unknown-paper"]), default);

        Assert.Equal(VisaTypeErrors.RequiredDocumentTypeUnknown, result.Error);
        Assert.Equal(["passport"], visaType.RequiredDocumentTypes);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private static UpdateVisaTypeCommand Command(Guid id, IReadOnlyCollection<string>? kinds) =>
        new(id, TestData.English("Student visa"), IsActive: true, kinds);

    private UpdateVisaTypeCommandHandler Handler() => new(_unitOfWork, _visaTypes, _documentTypes, _clock);
}
