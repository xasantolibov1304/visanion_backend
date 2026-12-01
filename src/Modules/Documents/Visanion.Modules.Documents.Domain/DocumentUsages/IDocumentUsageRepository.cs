namespace Visanion.Modules.Documents.Domain.DocumentUsages;

public interface IDocumentUsageRepository
{
    Task<DocumentUsage?> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    void Insert(DocumentUsage usage);

    Task RemoveForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
