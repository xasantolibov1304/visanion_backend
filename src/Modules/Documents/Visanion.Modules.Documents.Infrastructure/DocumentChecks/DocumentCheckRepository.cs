namespace Visanion.Modules.Documents.Infrastructure.DocumentChecks;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Infrastructure.Database;

internal sealed class DocumentCheckRepository(DocumentsDbContext dbContext) : IDocumentCheckRepository
{
    public async Task<DocumentCheck?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.DocumentChecks
            .Include(x => x.Findings)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> HasPendingAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.DocumentChecks.AnyAsync(
            x => x.UserId == userId && x.Status == DocumentCheckStatus.Pending,
            cancellationToken);

    public async Task<int> CountRequestedSinceAsync(Guid userId, DateTime sinceUtc, CancellationToken cancellationToken = default) =>
        await dbContext.DocumentChecks.CountAsync(
            x => x.UserId == userId && x.RequestedOnUtc >= sinceUtc && x.Status != DocumentCheckStatus.Failed,
            cancellationToken);

    public void Insert(DocumentCheck check) => dbContext.DocumentChecks.Add(check);

    public async Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        dbContext.DocumentChecks.RemoveRange(
            await dbContext.DocumentChecks.Where(x => x.UserId == userId).ToListAsync(cancellationToken));
}
