namespace Visanion.Common.Infrastructure.Authentication;

using System.Security.Claims;
using System.Text.Json;
using Visanion.Common.Application.Authorization;

internal static class RoleClaimMapper
{
    private const string RolesProperty = "roles";

    internal static void AddApplicationRoles(ClaimsIdentity identity)
    {
        var roles = RealmRoles(identity.FindFirst(TokenClaims.RealmAccess)?.Value)
            .Append(Roles.User)
            .Where(Roles.All.Contains)
            .Distinct(StringComparer.Ordinal);

        identity.AddClaims([.. roles.Select(role => new Claim(ClaimTypes.Role, role))]);
    }

    private static IEnumerable<string> RealmRoles(string? realmAccess)
    {
        if (string.IsNullOrWhiteSpace(realmAccess))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(realmAccess);

            return document.RootElement.ValueKind == JsonValueKind.Object
                   && document.RootElement.TryGetProperty(RolesProperty, out var roles)
                   && roles.ValueKind == JsonValueKind.Array
                ? [.. roles.EnumerateArray()
                    .Where(role => role.ValueKind == JsonValueKind.String)
                    .Select(role => role.GetString()!)]
                : [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
