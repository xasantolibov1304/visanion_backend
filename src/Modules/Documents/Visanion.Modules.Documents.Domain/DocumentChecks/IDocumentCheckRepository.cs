namespace Visanion.Modules.Documents.Domain.DocumentChecks;

public interface IDocumentCheckRepository
{
    Task<DocumentCheck?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> HasPendingAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<int> CountRequestedSinceAsync(Guid userId, DateTime sinceUtc, CancellationToken cancellationToken = default);

    void Insert(DocumentCheck check);

    Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
