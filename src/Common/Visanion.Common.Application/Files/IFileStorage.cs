namespace Visanion.Common.Application.Files;

public interface IFileStorage
{
    Task UploadAsync(string key, StoredFile file, CancellationToken cancellationToken = default);

    Task<StoredFile?> DownloadAsync(string key, CancellationToken cancellationToken = default);

    Task DeleteAsync(string key, CancellationToken cancellationToken = default);

    Task<Uri> GetDownloadUrlAsync(string key, TimeSpan lifetime, CancellationToken cancellationToken = default);
}
