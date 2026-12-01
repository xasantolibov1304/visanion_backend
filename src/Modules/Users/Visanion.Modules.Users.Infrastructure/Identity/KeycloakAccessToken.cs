namespace Visanion.Modules.Users.Infrastructure.Identity;

using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.IdentityModel.Tokens;
using Visanion.Modules.Users.Application.Abstractions.Identity;

internal static class KeycloakAccessToken
{
    private const char SegmentSeparator = '.';
    private const int PayloadSegment = 1;

    internal static IdentityTokens ToIdentityTokens(KeycloakTokenResponse response, DateTime utcNow)
    {
        var claims = ReadClaims(response.AccessToken);

        return new IdentityTokens(
            Guid.Parse(claims.Subject),
            claims.Email ?? string.Empty,
            claims.EmailVerified,
            claims.RealmAccess?.Roles ?? [],
            response.AccessToken,
            utcNow.AddSeconds(response.ExpiresIn),
            response.RefreshToken ?? string.Empty,
            utcNow.AddSeconds(response.RefreshExpiresIn));
    }

    private static AccessTokenClaims ReadClaims(string accessToken)
    {
        var segments = accessToken.Split(SegmentSeparator);
        if (segments.Length <= PayloadSegment)
        {
            throw new JsonException("Keycloak returned a malformed access token");
        }

        return JsonSerializer.Deserialize<AccessTokenClaims>(Base64UrlEncoder.DecodeBytes(segments[PayloadSegment]))
               ?? throw new JsonException("Keycloak returned an access token without claims");
    }

    private sealed record AccessTokenClaims(
        [property: JsonPropertyName("sub")] string Subject,
        [property: JsonPropertyName("email")] string? Email,
        [property: JsonPropertyName("email_verified")] bool EmailVerified,
        [property: JsonPropertyName("realm_access")] RealmAccessClaim? RealmAccess);

    private sealed record RealmAccessClaim([property: JsonPropertyName("roles")] string[]? Roles);
}
