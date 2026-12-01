namespace Visanion.Modules.Users.UnitTests.Sessions;

using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Sessions.Logout;
using Visanion.Modules.Users.Domain.Accounts;

public class LogoutCommandHandlerTests
{
    private readonly FakeIdentityProviderClient _identity = new(new FakeUnitOfWork());

    [Fact]
    public async Task Handle_EndsTheKeycloakSession()
    {
        var result = await new LogoutCommandHandler(_identity).Handle(new LogoutCommand("refresh-1"), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(["refresh-1"], _identity.SignedOutTokens);
    }

    [Fact]
    public async Task Handle_WhenKeycloakIsUnavailable_ReportsIt()
    {
        _identity.Failure = Result.Failure(AccountErrors.IdentityUnavailable);

        var result = await new LogoutCommandHandler(_identity).Handle(new LogoutCommand("refresh-1"), default);

        Assert.Equal(AccountErrors.IdentityUnavailable, result.Error);
    }
}
