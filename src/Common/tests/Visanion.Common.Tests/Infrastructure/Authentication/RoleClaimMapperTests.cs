namespace Visanion.Common.Tests.Infrastructure.Authentication;

using System.Security.Claims;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Infrastructure.Authentication;

public class RoleClaimMapperTests
{
    [Fact]
    public void AddApplicationRoles_WhenNoRealmAccess_GrantsUser()
    {
        var identity = Identity();

        RoleClaimMapper.AddApplicationRoles(identity);

        Assert.Equal([Roles.User], RolesOf(identity));
    }

    [Fact]
    public void AddApplicationRoles_WhenAdminRealmRole_GrantsAdminAndUser()
    {
        var identity = Identity(RealmAccess("""{"roles":["admin","offline_access"]}"""));

        RoleClaimMapper.AddApplicationRoles(identity);

        Assert.Equal([Roles.Admin, Roles.User], RolesOf(identity));
    }

    [Fact]
    public void AddApplicationRoles_IgnoresUnknownRealmRoles()
    {
        var identity = Identity(RealmAccess("""{"roles":["superuser","default-roles-visanion"]}"""));

        RoleClaimMapper.AddApplicationRoles(identity);

        Assert.Equal([Roles.User], RolesOf(identity));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("""["admin"]""")]
    [InlineData("""{"roles":"admin"}""")]
    public void AddApplicationRoles_WhenRealmAccessIsMalformed_GrantsUserOnly(string realmAccess)
    {
        var identity = Identity(RealmAccess(realmAccess));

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

    private static Claim RealmAccess(string json) => new("realm_access", json, "JSON");

    private static ClaimsIdentity Identity(params Claim[] claims) =>
        new([new Claim("sub", Guid.NewGuid().ToString()), .. claims], "Bearer", "sub", ClaimTypes.Role);

    private static string[] RolesOf(ClaimsIdentity identity) =>
        [.. identity.FindAll(ClaimTypes.Role).Select(claim => claim.Value).Order(StringComparer.Ordinal)];
}
