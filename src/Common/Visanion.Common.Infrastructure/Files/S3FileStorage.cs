namespace Visanion.Common.Infrastructure.Files;

using System.Net;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Files;

internal sealed class S3FileStorage(
    IAmazonS3 client,
    IOptions<FileStorageOptions> options,
    IDateTimeProvider dateTimeProvider) : IFileStorage
{
    private const string NoSuchBucket = "NoSuchBucket";
    private const string HttpScheme = "http";

    private string Bucket => options.Value.Bucket;

    public async Task UploadAsync(string key, StoredFile file, CancellationToken cancellationToken = default)
    {
        try
        {
            await PutAsync(key, file, cancellationToken);
        }
        catch (AmazonS3Exception exception) when (exception.ErrorCode == NoSuchBucket)
        {
            await client.PutBucketAsync(new PutBucketRequest { BucketName = Bucket }, cancellationToken);
            await PutAsync(key, file, cancellationToken);
        }
    }

    public async Task<StoredFile?> DownloadAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await client.GetObjectAsync(Bucket, key, cancellationToken);
            using var content = new MemoryStream();
            await response.ResponseStream.CopyToAsync(content, cancellationToken);

            return new StoredFile(content.ToArray(), response.Headers.ContentType);
        }
        catch (AmazonS3Exception exception) when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task DeleteAsync(string key, CancellationToken cancellationToken = default) =>
        await client.DeleteObjectAsync(Bucket, key, cancellationToken);

    public async Task<Uri> GetDownloadUrlAsync(string key, TimeSpan lifetime, CancellationToken cancellationToken = default)
    {
        var url = await client.GetPreSignedURLAsync(new GetPreSignedUrlRequest
        {
            BucketName = Bucket,
            Key = key,
            Verb = HttpVerb.GET,
            Expires = dateTimeProvider.UtcNow.Add(lifetime),
            Protocol = UsesHttp() ? Protocol.HTTP : Protocol.HTTPS
        });

        return new Uri(url);
    }

    private async Task PutAsync(string key, StoredFile file, CancellationToken cancellationToken)
    {
        using var content = new MemoryStream(file.Content, writable: false);

        await client.PutObjectAsync(
            new PutObjectRequest
            {
                BucketName = Bucket,
                Key = key,
                InputStream = content,
                ContentType = file.ContentType
            },
            cancellationToken);
    }

    private bool UsesHttp() =>
        Uri.TryCreate(options.Value.ServiceUrl, UriKind.Absolute, out var serviceUrl)
        && serviceUrl.Scheme == HttpScheme;
}
