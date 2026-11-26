namespace Visanion.Modules.Catalog.Infrastructure.Countries;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Catalog.Domain.Countries;
using Visanion.Modules.Catalog.Infrastructure.Database;

internal sealed class CountryRepository(CatalogDbContext dbContext) : ICountryRepository
{
    public async Task<Country?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Countries
            .Include(x => x.Names)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Countries.AnyAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> IsCodeTakenAsync(string code, CancellationToken cancellationToken = default) =>
        await dbContext.Countries.AnyAsync(x => x.Code == code, cancellationToken);

    public void Insert(Country country) => dbContext.Countries.Add(country);
}
