namespace Visanion.Modules.Catalog.UnitTests.Countries;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.Countries.UpdateCountry;
using Visanion.Modules.Catalog.Domain.Countries;

public class UpdateCountryCommandHandlerTests
{
    private readonly FakeCountryRepository _countries = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_ReplacesTheNamesAndActivatesTheCountry()
    {
        var country = _countries.Add("US");
        country.Rename(new Dictionary<string, string> { ["en"] = "US", ["ru"] = "США" }, TestData.CreatedOnUtc);
        var englishId = country.Names.Single(name => name.Locale == "en").Id;
        var names = new Dictionary<string, string> { ["en"] = "United States", ["uz"] = "AQSH" };

        var result = await Handler().Handle(new UpdateCountryCommand(country.Id, names, IsActive: true), default);

        Assert.True(result.IsSuccess);
        Assert.True(country.IsActive);
        Assert.Equal(["en", "uz"], country.Names.Select(name => name.Locale).Order());
        var english = country.Names.Single(name => name.Locale == "en");
        Assert.Equal(englishId, english.Id);
        Assert.Equal("United States", english.Name);
        Assert.Equal(_clock.UtcNow, country.UpdatedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_DeactivatesTheCountry()
    {
        var country = _countries.Add("US");
        country.Activate(TestData.CreatedOnUtc);

        var result = await Handler().Handle(new UpdateCountryCommand(country.Id, TestData.English("United States"), IsActive: false), default);

        Assert.True(result.IsSuccess);
        Assert.False(country.IsActive);
    }

    [Fact]
    public async Task Handle_WhenTheCountryIsMissing_ReportsNotFound()
    {
        var result = await Handler().Handle(new UpdateCountryCommand(Guid.NewGuid(), TestData.English("Canada"), IsActive: true), default);

        Assert.Equal(CountryErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private UpdateCountryCommandHandler Handler() => new(_unitOfWork, _countries, _clock);
}
