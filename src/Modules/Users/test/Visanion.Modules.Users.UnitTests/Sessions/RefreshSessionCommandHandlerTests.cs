namespace Visanion.Modules.Users.UnitTests.Sessions;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Sessions.RefreshSession;
using Visanion.Modules.Users.Domain.Sessions;

public class RefreshSessionCommandHandlerTests
{
    private readonly FakeSessionRepository _sessions = new();
    private readonly FakeUserRepository _users = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeRefreshTokenGenerator _refreshTokens = new();
    private readonly FakeAccessTokenIssuer _accessTokens = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_RotatesTheRefreshToken()
    {
        var session = StartSession("old");

        var result = await Handler().Handle(new RefreshSessionCommand("old"), default);

        Assert.Equal("refresh-1", result.Data.RefreshToken);
        Assert.Equal("hash:refresh-1", session.RefreshTokenHash);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenAnOldTokenIsReused_RevokesTheSessionAndSavesIt()
    {
        var session = StartSession("old");
        await Handler().Handle(new RefreshSessionCommand("old"), default);

        var result = await Handler().Handle(new RefreshSessionCommand("old"), default);

        Assert.Equal(SessionErrors.Invalid, result.Error);
        Assert.NotNull(session.RevokedOnUtc);
        Assert.Equal(2, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheTokenIsUnknown_ReportsInvalid()
    {
        var result = await Handler().Handle(new RefreshSessionCommand("unknown"), default);

        Assert.Equal(SessionErrors.Invalid, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private Session StartSession(string refreshToken)
    {
        var session = Session.Start(Guid.NewGuid(), _refreshTokens.HashOf(refreshToken), _clock.UtcNow.AddDays(-1), _refreshTokens.Lifetime);
        _sessions.Insert(session);
        return session;
    }

    private RefreshSessionCommandHandler Handler() =>
        new(_unitOfWork, _sessions, _users, _refreshTokens, _accessTokens, _clock);
}
