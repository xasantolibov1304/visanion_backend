namespace Visanion.Modules.Catalog.Domain.SuccessStories;

public interface ISuccessStoryRepository
{
    Task<SuccessStory?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    void Insert(SuccessStory successStory);

    void Remove(SuccessStory successStory);
}
