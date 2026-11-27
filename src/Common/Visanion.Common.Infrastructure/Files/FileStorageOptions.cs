namespace Visanion.Common.Infrastructure.Files;

public sealed class FileStorageOptions
{
    public const string SectionName = "Storage";

    public string ServiceUrl { get; init; } = string.Empty;

    public string Region { get; init; } = "us-east-1";

    public string AccessKey { get; init; } = string.Empty;

    public string SecretKey { get; init; } = string.Empty;

    public string Bucket { get; init; } = string.Empty;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(AccessKey)
        && !string.IsNullOrWhiteSpace(SecretKey)
        && !string.IsNullOrWhiteSpace(Bucket);
}
