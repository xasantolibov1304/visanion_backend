namespace Visanion.Modules.Catalog.UnitTests.VisaTypes;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.VisaTypes.CreateVisaType;
using Visanion.Modules.Catalog.Domain.Countries;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public class CreateVisaTypeCommandHandlerTests
{
    private readonly FakeCountryRepository _countries = new();
    private readonly FakeVisaTypeRepository _visaTypes = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_CreatesAnInactiveVisaTypeForTheCountry()
    {
        var country = _countries.Add("US");

        var result = await Handler().Handle(new CreateVisaTypeCommand(country.Id, "F-1", TestData.English("Student visa")), default);

        Assert.True(result.IsSuccess);
        var visaType = Assert.Single(_visaTypes.VisaTypes);
        Assert.Equal(country.Id, visaType.CountryId);
        Assert.Equal("F-1", visaType.Code);
        Assert.False(visaType.IsActive);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_AllowsTheSameCodeInAnotherCountry()
    {
        var us = _countries.Add("US");
        var ca = _countries.Add("CA");
        _visaTypes.Add(us.Id, "F-1");

        var result = await Handler().Handle(new CreateVisaTypeCommand(ca.Id, "F-1", TestData.English("Study permit")), default);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_WhenTheCountryIsMissing_ReportsCountryNotFound()
    {
        var result = await Handler().Handle(new CreateVisaTypeCommand(Guid.NewGuid(), "F-1", TestData.English("Student visa")), default);

        Assert.Equal(CountryErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheCodeIsTakenInTheCountry_ReportsCodeTaken()
    {
        var country = _countries.Add("US");
        _visaTypes.Add(country.Id, "F-1");

        var result = await Handler().Handle(new CreateVisaTypeCommand(country.Id, "F-1", TestData.English("Student visa")), default);

        Assert.Equal(VisaTypeErrors.CodeTaken, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private CreateVisaTypeCommandHandler Handler() => new(_unitOfWork, _visaTypes, _countries, _clock);
}
