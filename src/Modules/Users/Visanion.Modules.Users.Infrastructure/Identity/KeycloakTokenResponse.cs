namespace Visanion.Modules.Users.Infrastructure.Identity;

using System.Text.Json.Serialization;

internal sealed record KeycloakTokenResponse(
    [property: JsonPropertyName("access_token")] string AccessToken,
    [property: JsonPropertyName("expires_in")] int ExpiresIn,
    [property: JsonPropertyName("refresh_token")] string? RefreshToken,
    [property: JsonPropertyName("refresh_expires_in")] int RefreshExpiresIn);
