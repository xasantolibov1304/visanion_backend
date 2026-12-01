namespace Visanion.Modules.Users.UnitTests.Sessions;

using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Application.Sessions.Login;
using Visanion.Modules.Users.Domain.Accounts;

public class LoginCommandHandlerTests
{
    private static readonly LoginCommand Command = new(" aziz@example.com ", "long-password");

    private readonly FakeAccountRepository _accounts = new();
    private readonly FakeUserRepository _users = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeIdentityProviderClient _identity;
    private readonly FakeClock _clock = new();

    public LoginCommandHandlerTests()
    {
        _identity = new FakeIdentityProviderClient(_unitOfWork);
    }

    [Fact]
    public async Task Handle_ReturnsTheKeycloakTokens()
    {
        _accounts.Add(_identity.NextAccountId);

        var result = await Handler().Handle(Command, default);

        Assert.Equal($"access-{_identity.NextAccountId}", result.Data.AccessToken);
        Assert.Equal("refresh-1", result.Data.RefreshToken);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheAccountIsUnknownLocally_RecordsIt()
    {
        _identity.TokenEmailVerified = true;

        await Handler().Handle(Command, default);

        var account = Assert.Single(_accounts.Accounts);
        Assert.Equal(_identity.NextAccountId, account.Id);
        Assert.Equal("aziz@example.com", account.Email);
        Assert.True(account.EmailVerified);
    }

    [Fact]
    public async Task Handle_CopiesTheVerifiedEmailFromTheToken()
    {
        var account = _accounts.Add(_identity.NextAccountId);
        _identity.TokenEmailVerified = true;

        await Handler().Handle(Command, default);

        Assert.True(account.EmailVerified);
    }

    [Fact]
    public async Task Handle_CopiesTheRealmRolesOntoTheProfile()
    {
        var user = _users.Add(_identity.NextAccountId);
        _identity.TokenRoles = [Roles.Admin, "default-roles-visanion", "offline_access"];

        await Handler().Handle(Command, default);

        Assert.True(user.HasRole(Roles.Admin));
        Assert.Single(user.Roles);
    }

    [Fact]
    public async Task Handle_WhenTheCredentialsAreWrong_SavesNothing()
    {
        _identity.SignInFailure = Result.Failure<IdentityTokens>(AccountErrors.InvalidCredentials);

        var result = await Handler().Handle(Command, default);

        Assert.Equal(AccountErrors.InvalidCredentials, result.Error);
        Assert.Empty(_accounts.Accounts);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Theory]
    [InlineData("", "long-password")]
    [InlineData("aziz@example.com", "")]
    public void Validator_RejectsMissingInput(string email, string password) =>
        Assert.False(new LoginCommandValidator().Validate(new LoginCommand(email, password)).IsValid);

    private LoginCommandHandler Handler() => new(_unitOfWork, _identity, _accounts, _users, _clock);
}
