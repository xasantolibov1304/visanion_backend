namespace Visanion.Modules.Catalog.UnitTests.VisaTypes;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.VisaTypes.CreateVisaType;
using Visanion.Modules.Catalog.Domain.Countries;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public class CreateVisaTypeCommandHandlerTests
{
    private readonly FakeCountryRepository _countries = new();
    private readonly FakeVisaTypeRepository _visaTypes = new();
    private readonly FakeDocumentTypeRepository _documentTypes = new("passport", "i20-form", "financial-documents", "employment-letter");
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_CreatesAnInactiveVisaTypeForTheCountry()
    {
        var country = _countries.Add("US");

        var result = await Handler().Handle(Command(country.Id), default);

        Assert.True(result.IsSuccess);
        var visaType = Assert.Single(_visaTypes.VisaTypes);
        Assert.Equal(country.Id, visaType.CountryId);
        Assert.Equal("F-1", visaType.Code);
        Assert.False(visaType.IsActive);
        Assert.Empty(visaType.RequiredDocumentTypes);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_SavesTheRequiredDocumentTypes()
    {
        var country = _countries.Add("US");

        var result = await Handler().Handle(
            Command(country.Id) with { RequiredDocumentTypes = ["passport", "i20-form"] },
            default);

        Assert.True(result.IsSuccess);
        var visaType = Assert.Single(_visaTypes.VisaTypes);
        Assert.Equal(["passport", "i20-form"], visaType.RequiredDocumentTypes);
    }

    [Fact]
    public async Task Handle_AllowsTheSameCodeInAnotherCountry()
    {
        var us = _countries.Add("US");
        var ca = _countries.Add("CA");
        _visaTypes.Add(us.Id, "F-1");

        var result = await Handler().Handle(Command(ca.Id), default);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_WhenTheCountryIsMissing_ReportsCountryNotFound()
    {
        var result = await Handler().Handle(Command(Guid.NewGuid()), default);

        Assert.Equal(CountryErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheCodeIsTakenInTheCountry_ReportsCodeTaken()
    {
        var country = _countries.Add("US");
        _visaTypes.Add(country.Id, "F-1");

        var result = await Handler().Handle(Command(country.Id), default);

        Assert.Equal(VisaTypeErrors.CodeTaken, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenARequiredDocumentTypeIsNotInTheCatalog_ReportsIt()
    {
        var country = _countries.Add("US");

        var result = await Handler().Handle(Command(country.Id) with { RequiredDocumentTypes = ["passport", "unknown-paper"] }, default);

        Assert.Equal(VisaTypeErrors.RequiredDocumentTypeUnknown, result.Error);
        Assert.Empty(_visaTypes.VisaTypes);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private static CreateVisaTypeCommand Command(Guid countryId) =>
        new(countryId, "F-1", TestData.English("Student visa"), []);

    private CreateVisaTypeCommandHandler Handler() => new(_unitOfWork, _visaTypes, _countries, _documentTypes, _clock);
}
