namespace Visanion.Modules.Users.UnitTests.Sessions;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Sessions.Logout;
using Visanion.Modules.Users.Domain.Sessions;

public class LogoutCommandHandlerTests
{
    private readonly FakeSessionRepository _sessions = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeRefreshTokenGenerator _refreshTokens = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_RevokesTheSession()
    {
        var session = Session.Start(Guid.NewGuid(), _refreshTokens.HashOf("token"), _clock.UtcNow, _refreshTokens.Lifetime);
        _sessions.Insert(session);

        var result = await Handler().Handle(new LogoutCommand("token"), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(_clock.UtcNow, session.RevokedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheTokenIsUnknown_Succeeds()
    {
        var result = await Handler().Handle(new LogoutCommand("unknown"), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private LogoutCommandHandler Handler() => new(_unitOfWork, _sessions, _refreshTokens, _clock);
}
