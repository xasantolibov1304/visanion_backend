namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Users.SetUserRole;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Domain.Users;

public class SetUserRoleCommandHandlerTests
{
    private readonly FakeUserRepository _users = new();
    private readonly FakeAccountRepository _accounts = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeIdentityProviderClient _identity;

    public SetUserRoleCommandHandlerTests()
    {
        _identity = new FakeIdentityProviderClient(_unitOfWork);
    }

    [Fact]
    public async Task Handle_MakesTheUserAnAdminInKeycloakAndLocally()
    {
        var user = _users.Add(Guid.NewGuid());

        var result = await Handler().Handle(new SetUserRoleCommand(user.Id, Roles.Admin), default);

        Assert.True(result.IsSuccess);
        Assert.Equal([Roles.Admin], _identity.AssignedRoles[user.Id]);
        Assert.True(user.HasRole(Roles.Admin));
        Assert.Equal(0, _identity.SaveCountAtFirstChange);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_EndsTheUsersSessionsSoTheNewRoleApplies()
    {
        var user = _users.Add(Guid.NewGuid());

        await Handler().Handle(new SetUserRoleCommand(user.Id, Roles.Admin), default);

        Assert.Contains(user.Id, _identity.SignedOutEverywhere);
    }

    [Fact]
    public async Task Handle_TurnsAnAdminBackIntoAPlainUser()
    {
        var user = _users.Add(Guid.NewGuid());
        user.SetRoles([Roles.Admin]);

        var result = await Handler().Handle(new SetUserRoleCommand(user.Id, Roles.User), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(_identity.AssignedRoles[user.Id]);
        Assert.Empty(user.Roles);
    }

    [Fact]
    public async Task Handle_WhenKeycloakFails_KeepsTheLocalRole()
    {
        var user = _users.Add(Guid.NewGuid());
        _identity.Failure = Result.Failure(AccountErrors.IdentityUnavailable);

        var result = await Handler().Handle(new SetUserRoleCommand(user.Id, Roles.Admin), default);

        Assert.Equal(AccountErrors.IdentityUnavailable, result.Error);
        Assert.Empty(user.Roles);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheAdminChangesTheirOwnRole_Refuses()
    {
        var self = _users.Add(_currentUser.UserId);
        self.SetRoles([Roles.Admin]);

        var result = await Handler().Handle(new SetUserRoleCommand(self.Id, Roles.User), default);

        Assert.Equal(UserErrors.CannotChangeOwnRole, result.Error);
        Assert.True(self.HasRole(Roles.Admin));
        Assert.Empty(_identity.AssignedRoles);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheAccountHasNoProfile_AsksForAProfile()
    {
        var account = _accounts.Add(Guid.NewGuid());

        var result = await Handler().Handle(new SetUserRoleCommand(account.Id, Roles.Admin), default);

        Assert.Equal(UserErrors.ProfileRequired, result.Error);
    }

    [Fact]
    public async Task Handle_WhenTheAccountDoesNotExist_ReportsNotFound()
    {
        var result = await Handler().Handle(new SetUserRoleCommand(Guid.NewGuid(), Roles.Admin), default);

        Assert.Equal(AccountErrors.NotFound, result.Error);
    }

    private SetUserRoleCommandHandler Handler() => new(_unitOfWork, _users, _accounts, _identity, _currentUser);
}
