namespace Visanion.Common.Tests.Infrastructure.Authentication;

using System.Security.Claims;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Infrastructure.Authentication;

public class RoleClaimMapperTests
{
    [Fact]
    public void AddApplicationRoles_WhenNoRoleClaim_GrantsUser()
    {
        var identity = Identity();

        RoleClaimMapper.AddApplicationRoles(identity);

        Assert.Equal([Roles.User], RolesOf(identity));
    }

    [Fact]
    public void AddApplicationRoles_WhenAdminClaim_GrantsAdminAndUser()
    {
        var identity = Identity(new Claim("app_roles", Roles.Admin));

        RoleClaimMapper.AddApplicationRoles(identity);

        Assert.Equal([Roles.Admin, Roles.User], RolesOf(identity));
    }

    [Fact]
    public void AddApplicationRoles_IgnoresUnknownRoles()
    {
        var identity = Identity(new Claim("app_roles", "superuser"), new Claim("app_roles", Roles.User));

        RoleClaimMapper.AddApplicationRoles(identity);

        Assert.Equal([Roles.User], RolesOf(identity));
    }

    [Fact]
    public void AddApplicationRoles_DoesNotTreatAPlainRoleClaimAsAnApplicationRole()
    {
        var identity = Identity(new Claim("role", Roles.Admin));

        RoleClaimMapper.AddApplicationRoles(identity);

        Assert.DoesNotContain(Roles.Admin, RolesOf(identity));
    }

    private static ClaimsIdentity Identity(params Claim[] claims) =>
        new([new Claim("sub", Guid.NewGuid().ToString()), .. claims], "Bearer", "sub", ClaimTypes.Role);

    private static string[] RolesOf(ClaimsIdentity identity) =>
        [.. identity.FindAll(ClaimTypes.Role).Select(claim => claim.Value).Order(StringComparer.Ordinal)];
}
