namespace Visanion.Common.Infrastructure.Files;

using Visanion.Common.Application.Files;

internal sealed class UnavailableFileStorage : IFileStorage
{
    public Task UploadAsync(string key, StoredFile file, CancellationToken cancellationToken = default) =>
        throw NotConfigured();

    public Task<StoredFile?> DownloadAsync(string key, CancellationToken cancellationToken = default) =>
        throw NotConfigured();

    public Task DeleteAsync(string key, CancellationToken cancellationToken = default) =>
        throw NotConfigured();

    public Task<Uri> GetDownloadUrlAsync(string key, TimeSpan lifetime, CancellationToken cancellationToken = default) =>
        throw NotConfigured();

    private static InvalidOperationException NotConfigured() =>
        new("File storage is not configured; set Storage:AccessKey, Storage:SecretKey and Storage:Bucket");
}
