namespace Visanion.Modules.Catalog.Domain.DocumentTypes;

public interface IDocumentTypeRepository
{
    Task<DocumentType?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> IsCodeTakenAsync(string code, CancellationToken cancellationToken = default);

    Task<bool> AllExistAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default);

    void Insert(DocumentType documentType);

    void Remove(DocumentType documentType);
}
