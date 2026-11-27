namespace Visanion.Modules.Catalog.Infrastructure.PromptVersions;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Catalog.Domain.PromptVersions;
using Visanion.Modules.Catalog.Infrastructure.Database;

internal sealed class PromptVersionRepository(CatalogDbContext dbContext) : IPromptVersionRepository
{
    public async Task<PromptVersion?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.PromptVersions.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<PromptVersion?> GetActiveAsync(
        PromptPurpose purpose,
        Guid visaTypeId,
        CancellationToken cancellationToken = default) =>
        await dbContext.PromptVersions
            .Where(x => x.Purpose == purpose && x.VisaTypeId == visaTypeId && x.Status == PromptVersionStatus.Active)
            .OrderByDescending(x => x.ActivatedOnUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<int> GetLastVersionNumberAsync(
        PromptPurpose purpose,
        Guid visaTypeId,
        CancellationToken cancellationToken = default) =>
        await dbContext.PromptVersions
            .Where(x => x.Purpose == purpose && x.VisaTypeId == visaTypeId)
            .MaxAsync(x => (int?)x.Version, cancellationToken) ?? 0;

    public void Insert(PromptVersion promptVersion) => dbContext.PromptVersions.Add(promptVersion);

    public void Remove(PromptVersion promptVersion) => dbContext.PromptVersions.Remove(promptVersion);
}
