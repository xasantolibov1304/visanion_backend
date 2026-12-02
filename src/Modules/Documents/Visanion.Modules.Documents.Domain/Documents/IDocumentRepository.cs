namespace Visanion.Modules.Documents.Domain.Documents;

public interface IDocumentRepository
{
    Task<Document?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<int> CountUploadedSinceAsync(Guid userId, DateTime sinceUtc, CancellationToken cancellationToken = default);

    Task<bool> HasKindAsync(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        string kind,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> GetReadyIdsAsync(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> GetIdsWithExpiredFilesAsync(
        DateTime utcNow,
        int limit,
        CancellationToken cancellationToken = default);

    void Insert(Document document);

    void Remove(Document document);

    Task<IReadOnlyList<string>> GetStoredFileKeysAsync(Guid userId, CancellationToken cancellationToken = default);

    Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
