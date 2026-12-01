namespace Visanion.Modules.Users.UnitTests.Sessions;

using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Application.Sessions;
using Visanion.Modules.Users.Application.Sessions.RefreshSession;

public class RefreshSessionCommandHandlerTests
{
    private readonly FakeAccountRepository _accounts = new();
    private readonly FakeUserRepository _users = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeIdentityProviderClient _identity;
    private readonly FakeClock _clock = new();

    public RefreshSessionCommandHandlerTests()
    {
        _identity = new FakeIdentityProviderClient(_unitOfWork);
    }

    [Fact]
    public async Task Handle_ReturnsTheNewTokens()
    {
        _accounts.Add(_identity.NextAccountId);

        var result = await Handler().Handle(new RefreshSessionCommand("refresh-0"), default);

        Assert.Equal("refresh-1", result.Data.RefreshToken);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenAnAdminRoleWasRemoved_RemovesItFromTheProfile()
    {
        var user = _users.Add(_identity.NextAccountId);
        user.SetRoles([Roles.Admin]);

        await Handler().Handle(new RefreshSessionCommand("refresh-0"), default);

        Assert.Empty(user.Roles);
    }

    [Fact]
    public async Task Handle_WhenTheSessionEnded_ReportsIt()
    {
        _identity.SignInFailure = Result.Failure<IdentityTokens>(SessionErrors.Invalid);

        var result = await Handler().Handle(new RefreshSessionCommand("refresh-0"), default);

        Assert.Equal(SessionErrors.Invalid, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public void Validator_RejectsAMissingToken() =>
        Assert.False(new RefreshSessionCommandValidator().Validate(new RefreshSessionCommand("")).IsValid);

    private RefreshSessionCommandHandler Handler() => new(_unitOfWork, _identity, _accounts, _users, _clock);
}
