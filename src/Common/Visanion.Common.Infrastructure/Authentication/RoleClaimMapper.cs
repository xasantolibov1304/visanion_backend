namespace Visanion.Common.Infrastructure.Authentication;

using System.Security.Claims;
using Visanion.Common.Application.Authorization;

internal static class RoleClaimMapper
{
    internal static void AddApplicationRoles(ClaimsIdentity identity)
    {
        var roles = identity.FindAll(TokenClaims.Roles)
            .Select(claim => claim.Value)
            .Append(Roles.User)
            .Where(Roles.All.Contains)
            .Distinct(StringComparer.Ordinal);

        identity.AddClaims([.. roles.Select(role => new Claim(ClaimTypes.Role, role))]);
    }
}
