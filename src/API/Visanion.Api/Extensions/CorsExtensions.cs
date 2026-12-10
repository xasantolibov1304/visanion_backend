namespace Visanion.Api.Extensions;

internal static class CorsExtensions
{
    internal const string FrontendPolicy = "Frontend";

    private const string AllowedOriginsKey = "Cors:AllowedOrigins";

    internal static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        string[] origins = ReadAllowedOrigins(configuration);

        services.AddCors(options => options.AddPolicy(FrontendPolicy, policy => policy
            .WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));

        return services;
    }

    private static string[] ReadAllowedOrigins(IConfiguration configuration)
    {
        string[] origins =
        [
            .. (configuration.GetSection(AllowedOriginsKey).Get<string[]>() ?? [])
                .Where(origin => !string.IsNullOrWhiteSpace(origin))
                .Select(origin => origin.Trim())
        ];

        var invalid = origins.FirstOrDefault(origin => !IsOrigin(origin));
        if (invalid is not null)
        {
            throw new InvalidOperationException(
                $"{AllowedOriginsKey} contains '{invalid}', which is not a scheme://host[:port] origin without a trailing slash");
        }

        return origins;
    }

    private static bool IsOrigin(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
        && string.Equals(uri.GetLeftPart(UriPartial.Authority), value, StringComparison.OrdinalIgnoreCase);
}
