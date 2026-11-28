namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Accounts;
using Visanion.Modules.Users.Application.Users.DeleteUser;
using Visanion.Modules.Users.IntegrationEvents;

public class DeleteUserCommandHandlerTests
{
    private readonly FakeIdentityProvider _identityProvider = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeEventOutbox _outbox;

    public DeleteUserCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
    }

    [Fact]
    public async Task Handle_RemovesTheAccountAndAnnouncesTheDeletion()
    {
        var userId = Guid.NewGuid();
        _identityProvider.AccountIds.Add(userId);

        var result = await Handler().Handle(new DeleteUserCommand(userId), default);

        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(userId, _identityProvider.AccountIds);
        Assert.Equal(userId, Assert.Single(_outbox.Events.OfType<UserDeletedIntegrationEvent>()).UserId);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheAdminTargetsTheirOwnAccount_RefusesAndKeepsIt()
    {
        _identityProvider.AccountIds.Add(_currentUser.UserId);

        var result = await Handler().Handle(new DeleteUserCommand(_currentUser.UserId), default);

        Assert.Equal(AccountErrors.CannotDeleteOwnAccount, result.Error);
        Assert.Contains(_currentUser.UserId, _identityProvider.AccountIds);
        Assert.Empty(_outbox.Events);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheAccountDoesNotExist_ReportsNotFound()
    {
        var result = await Handler().Handle(new DeleteUserCommand(Guid.NewGuid()), default);

        Assert.Equal(AccountErrors.NotFound, result.Error);
        Assert.Empty(_outbox.Events);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private DeleteUserCommandHandler Handler() =>
        new(_unitOfWork, _identityProvider, _currentUser, _outbox, new FakeClock());
}
