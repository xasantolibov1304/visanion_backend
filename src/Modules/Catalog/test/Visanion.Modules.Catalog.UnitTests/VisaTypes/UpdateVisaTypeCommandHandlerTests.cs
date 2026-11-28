namespace Visanion.Modules.Catalog.UnitTests.VisaTypes;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.VisaTypes.UpdateVisaType;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public class UpdateVisaTypeCommandHandlerTests
{
    private readonly FakeVisaTypeRepository _visaTypes = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_ReplacesTheRequiredDocumentKinds()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");
        visaType.RequireDocuments([RequiredDocumentKind.Passport], TestData.CreatedOnUtc);

        var result = await Handler().Handle(
            Command(visaType.Id, [RequiredDocumentKind.AdmissionLetter, RequiredDocumentKind.FinancialStatement]),
            default);

        Assert.True(result.IsSuccess);
        Assert.Equal([RequiredDocumentKind.AdmissionLetter, RequiredDocumentKind.FinancialStatement], visaType.RequiredDocumentKinds);
        Assert.Equal(_clock.UtcNow, visaType.UpdatedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheListIsOmitted_KeepsTheRequiredDocumentKinds()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");
        visaType.RequireDocuments([RequiredDocumentKind.Passport], TestData.CreatedOnUtc);

        var result = await Handler().Handle(Command(visaType.Id, null), default);

        Assert.True(result.IsSuccess);
        Assert.Equal([RequiredDocumentKind.Passport], visaType.RequiredDocumentKinds);
    }

    [Fact]
    public async Task Handle_WhenTheListIsEmpty_ClearsTheRequiredDocumentKinds()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");
        visaType.RequireDocuments([RequiredDocumentKind.Passport], TestData.CreatedOnUtc);

        var result = await Handler().Handle(Command(visaType.Id, []), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(visaType.RequiredDocumentKinds);
    }

    [Fact]
    public async Task Handle_WhenTheVisaTypeIsMissing_ReportsNotFound()
    {
        var result = await Handler().Handle(Command(Guid.NewGuid(), []), default);

        Assert.Equal(VisaTypeErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private static UpdateVisaTypeCommand Command(Guid id, IReadOnlyCollection<RequiredDocumentKind>? kinds) =>
        new(id, TestData.English("Student visa"), IsActive: true, kinds);

    private UpdateVisaTypeCommandHandler Handler() => new(_unitOfWork, _visaTypes, _clock);
}
