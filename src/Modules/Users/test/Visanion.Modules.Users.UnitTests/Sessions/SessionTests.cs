namespace Visanion.Modules.Users.UnitTests.Sessions;

using Visanion.Modules.Users.Domain.Sessions;

public class SessionTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);
    private static readonly TimeSpan Lifetime = TimeSpan.FromDays(30);

    private readonly Session _session = Session.Start(Guid.NewGuid(), "first", Now, Lifetime);

    [Fact]
    public void Refresh_RotatesTheTokenAndExtendsTheSession()
    {
        var result = _session.Refresh("first", "second", Now.AddDays(1), Lifetime);

        Assert.True(result.IsSuccess);
        Assert.Equal("second", _session.RefreshTokenHash);
        Assert.Equal("first", _session.PreviousRefreshTokenHash);
        Assert.Equal(Now.AddDays(31), _session.ExpiresOnUtc);
    }

    [Fact]
    public void Refresh_WhenThePreviousTokenIsReused_RevokesTheSession()
    {
        _session.Refresh("first", "second", Now.AddDays(1), Lifetime);

        var result = _session.Refresh("first", "third", Now.AddDays(2), Lifetime);

        Assert.Equal(SessionErrors.Invalid, result.Error);
        Assert.Equal(Now.AddDays(2), _session.RevokedOnUtc);
        Assert.Equal(SessionErrors.Invalid, _session.Refresh("second", "fourth", Now.AddDays(2), Lifetime).Error);
    }

    [Fact]
    public void Refresh_WhenExpired_Fails()
    {
        var result = _session.Refresh("first", "second", Now + Lifetime, Lifetime);

        Assert.Equal(SessionErrors.Invalid, result.Error);
        Assert.Equal("first", _session.RefreshTokenHash);
    }

    [Fact]
    public void Refresh_WhenRevoked_Fails()
    {
        _session.Revoke(Now);

        Assert.Equal(SessionErrors.Invalid, _session.Refresh("first", "second", Now, Lifetime).Error);
    }

    [Fact]
    public void Revoke_KeepsTheFirstRevocationTime()
    {
        _session.Revoke(Now);
        _session.Revoke(Now.AddHours(1));

        Assert.Equal(Now, _session.RevokedOnUtc);
    }
}
