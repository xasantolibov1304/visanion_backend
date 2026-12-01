namespace Visanion.Modules.Users.Infrastructure.Identity;

using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

internal sealed class KeycloakHealthCheck(IHttpClientFactory httpClientFactory, IOptions<KeycloakOptions> options)
    : IHealthCheck
{
    internal const string Name = "keycloak";

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var path = $"realms/{Uri.EscapeDataString(options.Value.Realm)}/.well-known/openid-configuration";

        try
        {
            using var response = await httpClientFactory.CreateClient(KeycloakHttp.ClientName).GetAsync(path, cancellationToken);

            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy($"Keycloak answered {(int)response.StatusCode}");
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            return HealthCheckResult.Unhealthy("Keycloak could not be reached");
        }
    }
}
