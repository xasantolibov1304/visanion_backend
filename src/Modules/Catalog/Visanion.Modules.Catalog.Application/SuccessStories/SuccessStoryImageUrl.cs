namespace Visanion.Modules.Catalog.Application.SuccessStories;

using Visanion.Common.Application.Files;

internal static class SuccessStoryImageUrl
{
    public static async Task<Uri?> CreateAsync(
        IFileStorage fileStorage,
        string? imageKey,
        CatalogOptions options,
        CancellationToken cancellationToken) =>
        imageKey is null
            ? null
            : await fileStorage.GetDownloadUrlAsync(
                imageKey,
                TimeSpan.FromMinutes(options.SuccessStoryImageUrlMinutes),
                cancellationToken);
}
