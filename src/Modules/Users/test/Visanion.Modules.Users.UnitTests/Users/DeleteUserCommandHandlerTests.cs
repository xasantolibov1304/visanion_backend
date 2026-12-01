namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Users.DeleteUser;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.IntegrationEvents;

public class DeleteUserCommandHandlerTests
{
    private readonly FakeAccountRepository _accounts = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeIdentityProviderClient _identity;
    private readonly FakeEventOutbox _outbox;

    public DeleteUserCommandHandlerTests()
    {
        _identity = new FakeIdentityProviderClient(_unitOfWork);
        _outbox = new FakeEventOutbox(_unitOfWork);
    }

    [Fact]
    public async Task Handle_RemovesTheAccountEverywhereAndAnnouncesTheDeletion()
    {
        var account = _accounts.Add(Guid.NewGuid());

        var result = await Handler().Handle(new DeleteUserCommand(account.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Contains(account.Id, _identity.DeletedAccounts);
        Assert.Empty(_accounts.Accounts);
        Assert.Equal(account.Id, Assert.Single(_outbox.Events.OfType<UserDeletedIntegrationEvent>()).UserId);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenKeycloakFails_KeepsTheAccount()
    {
        _accounts.Add(Guid.NewGuid());
        var account = _accounts.Accounts.Single();
        _identity.Failure = Result.Failure(AccountErrors.IdentityUnavailable);

        var result = await Handler().Handle(new DeleteUserCommand(account.Id), default);

        Assert.Equal(AccountErrors.IdentityUnavailable, result.Error);
        Assert.Single(_accounts.Accounts);
        Assert.Empty(_outbox.Events);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheAdminTargetsTheirOwnAccount_RefusesAndKeepsIt()
    {
        _accounts.Add(_currentUser.UserId);

        var result = await Handler().Handle(new DeleteUserCommand(_currentUser.UserId), default);

        Assert.Equal(AccountErrors.CannotDeleteOwnAccount, result.Error);
        Assert.Empty(_identity.DeletedAccounts);
        Assert.Empty(_outbox.Events);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheAccountDoesNotExist_ReportsNotFound()
    {
        var result = await Handler().Handle(new DeleteUserCommand(Guid.NewGuid()), default);

        Assert.Equal(AccountErrors.NotFound, result.Error);
        Assert.Empty(_identity.DeletedAccounts);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private DeleteUserCommandHandler Handler() =>
        new(_unitOfWork, _accounts, _identity, _currentUser, _outbox, new FakeClock());
}
