namespace Visanion.Modules.Catalog.UnitTests.Countries;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.Countries.CreateCountry;
using Visanion.Modules.Catalog.Domain.Countries;

public class CreateCountryCommandHandlerTests
{
    private readonly FakeCountryRepository _countries = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_CreatesAnInactiveCountryWithTrimmedNames()
    {
        var command = new CreateCountryCommand("JP", new Dictionary<string, string> { ["en"] = " Japan ", ["uz"] = "Yaponiya" });

        var result = await Handler().Handle(command, default);

        Assert.True(result.IsSuccess);
        var country = Assert.Single(_countries.Countries);
        Assert.Equal(result.Data, country.Id);
        Assert.False(country.IsActive);
        Assert.Contains(country.Names, name => name.Locale == "en" && name.Name == "Japan");
        Assert.All(country.Names, name => Assert.Equal(country.Id, name.CountryId));
        Assert.Equal(_clock.UtcNow, country.CreatedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheCodeIsTaken_ReportsCodeTaken()
    {
        _countries.Add("US");

        var result = await Handler().Handle(new CreateCountryCommand("US", TestData.English("United States")), default);

        Assert.Equal(CountryErrors.CodeTaken, result.Error);
        Assert.Single(_countries.Countries);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private CreateCountryCommandHandler Handler() => new(_unitOfWork, _countries, _clock);
}
