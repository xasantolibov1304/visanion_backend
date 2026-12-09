namespace Visanion.Modules.Catalog.Infrastructure.SuccessStories;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Catalog.Domain.SuccessStories;
using Visanion.Modules.Catalog.Infrastructure.Database;

internal sealed class SuccessStoryRepository(CatalogDbContext dbContext) : ISuccessStoryRepository
{
    public async Task<SuccessStory?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.SuccessStories
            .Include(x => x.Texts)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public void Insert(SuccessStory successStory) => dbContext.SuccessStories.Add(successStory);

    public void Remove(SuccessStory successStory) => dbContext.SuccessStories.Remove(successStory);
}
