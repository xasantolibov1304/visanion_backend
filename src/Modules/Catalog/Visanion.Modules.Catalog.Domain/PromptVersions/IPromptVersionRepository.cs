namespace Visanion.Modules.Catalog.Domain.PromptVersions;

public interface IPromptVersionRepository
{
    Task<PromptVersion?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<PromptVersion?> GetActiveAsync(PromptPurpose purpose, Guid visaTypeId, CancellationToken cancellationToken = default);

    Task<int> GetLastVersionNumberAsync(PromptPurpose purpose, Guid visaTypeId, CancellationToken cancellationToken = default);

    void Insert(PromptVersion promptVersion);

    void Remove(PromptVersion promptVersion);
}
