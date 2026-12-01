namespace Visanion.Modules.Users.Infrastructure.Identity;

using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

internal static class KeycloakHttp
{
    internal const string ClientName = "Keycloak";

    private const string JsonMediaType = "application/json";

    internal static StringContent Json(JsonNode body) =>
        new(body.ToJsonString(), Encoding.UTF8, JsonMediaType);

    internal static async Task<JsonNode?> ReadJsonAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

        return await JsonNode.ParseAsync(stream, cancellationToken: cancellationToken);
    }

    internal static async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

        return await JsonSerializer.DeserializeAsync<T>(stream, cancellationToken: cancellationToken)
               ?? throw new JsonException("Keycloak returned an empty body");
    }

    internal static bool IsNotFound(HttpResponseMessage response) => response.StatusCode == HttpStatusCode.NotFound;
}
