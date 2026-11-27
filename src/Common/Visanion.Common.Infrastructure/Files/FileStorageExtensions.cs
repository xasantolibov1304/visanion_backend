namespace Visanion.Common.Infrastructure.Files;

using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Application.Files;

public static class FileStorageExtensions
{
    public static IServiceCollection AddFileStorage(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(FileStorageOptions.SectionName);
        var options = section.Get<FileStorageOptions>() ?? new FileStorageOptions();

        services.Configure<FileStorageOptions>(section);

        if (!options.IsConfigured)
        {
            services.AddSingleton<IFileStorage, UnavailableFileStorage>();
            return services;
        }

        services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(
            new BasicAWSCredentials(options.AccessKey, options.SecretKey),
            CreateConfig(options)));

        services.AddSingleton<IFileStorage, S3FileStorage>();

        return services;
    }

    private static AmazonS3Config CreateConfig(FileStorageOptions options)
    {
        var config = new AmazonS3Config
        {
            RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
            ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED
        };

        if (string.IsNullOrWhiteSpace(options.ServiceUrl))
        {
            config.RegionEndpoint = RegionEndpoint.GetBySystemName(options.Region);
            return config;
        }

        config.ServiceURL = options.ServiceUrl;
        config.AuthenticationRegion = options.Region;
        config.ForcePathStyle = true;

        return config;
    }
}
