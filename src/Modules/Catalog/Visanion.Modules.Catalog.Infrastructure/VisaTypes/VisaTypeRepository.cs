namespace Visanion.Modules.Catalog.Infrastructure.VisaTypes;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Catalog.Domain.VisaTypes;
using Visanion.Modules.Catalog.Infrastructure.Database;

internal sealed class VisaTypeRepository(CatalogDbContext dbContext) : IVisaTypeRepository
{
    public async Task<VisaType?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.VisaTypes
            .Include(x => x.Names)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.VisaTypes.AnyAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> IsCodeTakenAsync(Guid countryId, string code, CancellationToken cancellationToken = default) =>
        await dbContext.VisaTypes.AnyAsync(x => x.CountryId == countryId && x.Code == code, cancellationToken);

    public async Task<bool> AnyRequiresDocumentTypeAsync(string documentTypeCode, CancellationToken cancellationToken = default) =>
        await dbContext.VisaTypes.AnyAsync(x => x.RequiredDocumentTypes.Contains(documentTypeCode), cancellationToken);

    public void Insert(VisaType visaType) => dbContext.VisaTypes.Add(visaType);
}
