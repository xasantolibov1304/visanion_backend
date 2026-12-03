namespace Visanion.Modules.Documents.Infrastructure.Documents;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Infrastructure.Database;

internal sealed class DocumentRepository(DocumentsDbContext dbContext) : IDocumentRepository
{
    public async Task<Document?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Documents
            .Include(x => x.Fields)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<int> CountUploadedSinceAsync(Guid userId, DateTime sinceUtc, CancellationToken cancellationToken = default) =>
        await dbContext.Documents.CountAsync(
            x => x.UserId == userId && x.UploadedOnUtc >= sinceUtc && x.Status != DocumentStatus.Failed,
            cancellationToken);

    public async Task<bool> HasKindAsync(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        string kind,
        CancellationToken cancellationToken = default) =>
        await dbContext.Documents.AnyAsync(
            x => x.UserId == userId
                 && x.CountryCode == countryCode
                 && x.VisaTypeCode == visaTypeCode
                 && x.Kind == kind
                 && x.Status != DocumentStatus.Failed,
            cancellationToken);

    public async Task<IReadOnlyList<Guid>> GetReadyIdsAsync(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        await dbContext.Documents
            .Where(x => x.UserId == userId
                        && x.CountryCode == countryCode
                        && x.VisaTypeCode == visaTypeCode
                        && x.Status == DocumentStatus.Ready)
            .OrderBy(x => x.UploadedOnUtc)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> GetIdsWithExpiredFilesAsync(
        DateTime utcNow,
        int limit,
        CancellationToken cancellationToken = default) =>
        await dbContext.Documents
            .Where(x => x.FileDeletedOnUtc == null && x.FileExpiresOnUtc <= utcNow)
            .OrderBy(x => x.FileExpiresOnUtc)
            .Select(x => x.Id)
            .Take(limit)
            .ToListAsync(cancellationToken);

    public void Insert(Document document) => dbContext.Documents.Add(document);

    public void Remove(Document document) => dbContext.Documents.Remove(document);

    public async Task<IReadOnlyList<string>> GetStoredFileKeysAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.Documents
            .Where(x => x.UserId == userId && x.FileDeletedOnUtc == null)
            .Select(x => x.StorageKey)
            .ToListAsync(cancellationToken);

    public async Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        dbContext.Documents.RemoveRange(
            await dbContext.Documents.Where(x => x.UserId == userId).ToListAsync(cancellationToken));
}
