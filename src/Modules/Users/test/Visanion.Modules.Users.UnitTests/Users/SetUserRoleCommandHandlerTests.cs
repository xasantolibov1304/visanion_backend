namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Common.Application.Authorization;
using Visanion.Modules.Users.Application.Accounts;
using Visanion.Modules.Users.Application.Users.SetUserRole;
using Visanion.Modules.Users.Domain.Users;

public class SetUserRoleCommandHandlerTests
{
    private readonly FakeUserRepository _users = new();
    private readonly FakeIdentityProvider _identityProvider = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();

    [Fact]
    public async Task Handle_MakesTheUserAnAdmin()
    {
        var user = _users.Add(Guid.NewGuid());

        var result = await Handler().Handle(new SetUserRoleCommand(user.Id, Roles.Admin), default);

        Assert.True(result.IsSuccess);
        Assert.True(user.HasRole(Roles.Admin));
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_TurnsAnAdminBackIntoAPlainUser()
    {
        var user = _users.Add(Guid.NewGuid());
        user.SetRoles([Roles.Admin]);

        var result = await Handler().Handle(new SetUserRoleCommand(user.Id, Roles.User), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(user.Roles);
    }

    [Fact]
    public async Task Handle_WhenTheRoleIsAlreadySet_KeepsASingleRole()
    {
        var user = _users.Add(Guid.NewGuid());
        user.SetRoles([Roles.Admin]);

        await Handler().Handle(new SetUserRoleCommand(user.Id, Roles.Admin), default);

        Assert.Single(user.Roles);
    }

    [Fact]
    public async Task Handle_WhenTheAdminChangesTheirOwnRole_Refuses()
    {
        var self = _users.Add(_currentUser.UserId);
        self.SetRoles([Roles.Admin]);

        var result = await Handler().Handle(new SetUserRoleCommand(self.Id, Roles.User), default);

        Assert.Equal(UserErrors.CannotChangeOwnRole, result.Error);
        Assert.True(self.HasRole(Roles.Admin));
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheAccountHasNoProfile_AsksForAProfile()
    {
        var accountId = Guid.NewGuid();
        _identityProvider.AccountIds.Add(accountId);

        var result = await Handler().Handle(new SetUserRoleCommand(accountId, Roles.Admin), default);

        Assert.Equal(UserErrors.ProfileRequired, result.Error);
    }

    [Fact]
    public async Task Handle_WhenTheAccountDoesNotExist_ReportsNotFound()
    {
        var result = await Handler().Handle(new SetUserRoleCommand(Guid.NewGuid(), Roles.Admin), default);

        Assert.Equal(AccountErrors.NotFound, result.Error);
    }

    private SetUserRoleCommandHandler Handler() => new(_unitOfWork, _users, _identityProvider, _currentUser);
}
