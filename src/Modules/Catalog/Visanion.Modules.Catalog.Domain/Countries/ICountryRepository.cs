namespace Visanion.Modules.Catalog.Domain.Countries;

public interface ICountryRepository
{
    Task<Country?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> IsCodeTakenAsync(string code, CancellationToken cancellationToken = default);

    void Insert(Country country);
}
