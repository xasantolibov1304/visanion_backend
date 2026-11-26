namespace Visanion.Modules.Users.UnitTests.Sessions;

using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Accounts;
using Visanion.Modules.Users.Application.Sessions.Login;

public class LoginCommandHandlerTests
{
    private static readonly LoginCommand Command = new("aziz@example.com", "long-password");

    private readonly FakeIdentityProvider _identity = new();
    private readonly FakeSessionRepository _sessions = new();
    private readonly FakeUserRepository _users = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeRefreshTokenGenerator _refreshTokens = new();
    private readonly FakeAccessTokenIssuer _accessTokens = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_StartsASessionAndReturnsTokens()
    {
        var userId = _identity.VerifyResult.Data;
        _users.Add(userId);

        var result = await Handler().Handle(Command, default);

        var session = Assert.Single(_sessions.Sessions);
        Assert.Equal(userId, session.UserId);
        Assert.Equal("hash:refresh-1", session.RefreshTokenHash);
        Assert.Equal("refresh-1", result.Data.RefreshToken);
        Assert.Equal($"access-{userId}", result.Data.AccessToken);
        Assert.Equal(session.ExpiresOnUtc, result.Data.RefreshTokenExpiresOnUtc);
        Assert.Equal("Asia/Tashkent", _accessTokens.IssuedTimeZone);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheProfileIsMissing_IssuesATokenWithoutRolesOrTimeZone()
    {
        var result = await Handler().Handle(Command, default);

        Assert.True(result.IsSuccess);
        Assert.Empty(_accessTokens.IssuedRoles!);
        Assert.Null(_accessTokens.IssuedTimeZone);
    }

    [Fact]
    public async Task Handle_WhenTheCredentialsAreWrong_StartsNoSession()
    {
        _identity.VerifyResult = Result.Failure<Guid>(AccountErrors.InvalidCredentials);

        var result = await Handler().Handle(Command, default);

        Assert.Equal(AccountErrors.InvalidCredentials, result.Error);
        Assert.Empty(_sessions.Sessions);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private LoginCommandHandler Handler() =>
        new(_unitOfWork, _identity, _sessions, _users, _refreshTokens, _accessTokens, _clock);
}
