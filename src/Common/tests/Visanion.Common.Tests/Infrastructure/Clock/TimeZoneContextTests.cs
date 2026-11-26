namespace Visanion.Common.Tests.Infrastructure.Clock;

using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Visanion.Common.Infrastructure.Clock;
using Visanion.Common.Tests.Fakes;

public class TimeZoneContextTests
{
    private readonly FakeClock _clock = new() { UtcNow = new DateTime(2026, 3, 1, 20, 30, 0, DateTimeKind.Utc) };

    [Fact]
    public void Today_UsesTheUsersTimeZone()
    {
        var context = Context("Asia/Tashkent");

        Assert.Equal(new DateOnly(2026, 3, 2), context.Today());
    }

    [Fact]
    public void Today_WhenTimeZoneIsMissing_UsesUtc()
    {
        var context = Context(timeZoneId: null);

        Assert.Equal(new DateOnly(2026, 3, 1), context.Today());
    }

    [Fact]
    public void Today_WhenTimeZoneIsUnknown_UsesUtc()
    {
        var context = Context("Mars/Olympus");

        Assert.Equal(new DateOnly(2026, 3, 1), context.Today());
    }

    [Fact]
    public void ToLocal_ConvertsUtcToTheUsersTimeZone()
    {
        var context = Context("America/New_York");

        var local = context.ToLocal(new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc));

        Assert.Equal(new DateTime(2026, 7, 1, 8, 0, 0, DateTimeKind.Unspecified), local);
    }

    private TimeZoneContext Context(string? timeZoneId)
    {
        Claim[] claims = timeZoneId is null ? [] : [new Claim("time_zone", timeZoneId)];
        var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer")) };

        return new TimeZoneContext(new HttpContextAccessor { HttpContext = httpContext }, _clock);
    }
}
