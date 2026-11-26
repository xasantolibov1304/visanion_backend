namespace Visanion.Common.Tests.Infrastructure.Authentication;

using System.Security.Claims;
using Visanion.Common.Infrastructure.Authentication;

public class ClaimsPrincipalExtensionsTests
{
    [Fact]
    public void GetUserId_ReadsTheSubjectClaim()
    {
        var userId = Guid.NewGuid();

        var principal = Principal(new Claim("sub", userId.ToString()));

        Assert.Equal(userId, principal.GetUserId());
    }

    [Theory]
    [InlineData("not-a-guid")]
    [InlineData("")]
    public void GetUserId_WhenSubjectIsNotAGuid_ReturnsNull(string subject)
    {
        var principal = Principal(new Claim("sub", subject));

        Assert.Null(principal.GetUserId());
    }

    [Fact]
    public void GetUserId_WhenSubjectIsMissing_ReturnsNull() =>
        Assert.Null(Principal().GetUserId());

    [Fact]
    public void GetTimeZoneId_ReadsTheTimeZoneClaim()
    {
        var principal = Principal(new Claim("time_zone", "Asia/Tashkent"));

        Assert.Equal("Asia/Tashkent", principal.GetTimeZoneId());
    }

    private static ClaimsPrincipal Principal(params Claim[] claims) => new(new ClaimsIdentity(claims, "Bearer"));
}
