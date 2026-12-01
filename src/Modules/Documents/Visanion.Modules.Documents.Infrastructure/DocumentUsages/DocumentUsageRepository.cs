namespace Visanion.Modules.Documents.Infrastructure.DocumentUsages;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Documents.Domain.DocumentUsages;
using Visanion.Modules.Documents.Infrastructure.Database;

internal sealed class DocumentUsageRepository(DocumentsDbContext dbContext) : IDocumentUsageRepository
{
    public async Task<DocumentUsage?> GetAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.DocumentUsages.SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public void Insert(DocumentUsage usage) => dbContext.DocumentUsages.Add(usage);

    public async Task RemoveForUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        if (await GetAsync(userId, cancellationToken) is { } usage)
        {
            dbContext.DocumentUsages.Remove(usage);
        }
    }
}
