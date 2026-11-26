namespace Visanion.Common.Infrastructure.Authentication;

using System.Security.Claims;
using Visanion.Common.Application.Authorization;

internal static class SupabaseRoleMapper
{
    internal static void AddApplicationRoles(ClaimsIdentity identity)
    {
        if (IsAnonymous(identity))
        {
            return;
        }

        var roles = identity.FindAll(SupabaseClaims.ApplicationRoles)
            .Select(claim => claim.Value)
            .Append(Roles.User)
            .Where(Roles.All.Contains)
            .Distinct(StringComparer.Ordinal);

        identity.AddClaims([.. roles.Select(role => new Claim(ClaimTypes.Role, role))]);
    }

    private static bool IsAnonymous(ClaimsIdentity identity) =>
        bool.TryParse(identity.FindFirst(SupabaseClaims.IsAnonymous)?.Value, out var isAnonymous) && isAnonymous;
}
