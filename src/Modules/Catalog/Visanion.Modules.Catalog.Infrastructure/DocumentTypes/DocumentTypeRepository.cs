namespace Visanion.Modules.Catalog.Infrastructure.DocumentTypes;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Catalog.Domain.DocumentTypes;
using Visanion.Modules.Catalog.Infrastructure.Database;

internal sealed class DocumentTypeRepository(CatalogDbContext dbContext) : IDocumentTypeRepository
{
    public async Task<DocumentType?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.DocumentTypes
            .Include(x => x.Names)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> IsCodeTakenAsync(string code, CancellationToken cancellationToken = default) =>
        await dbContext.DocumentTypes.AnyAsync(x => x.Code == code, cancellationToken);

    public async Task<bool> AllExistAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default)
    {
        string[] distinct = [.. codes.Distinct(StringComparer.Ordinal)];

        var found = await dbContext.DocumentTypes.CountAsync(x => distinct.Contains(x.Code), cancellationToken);

        return found == distinct.Length;
    }

    public void Insert(DocumentType documentType) => dbContext.DocumentTypes.Add(documentType);

    public void Remove(DocumentType documentType) => dbContext.DocumentTypes.Remove(documentType);
}
