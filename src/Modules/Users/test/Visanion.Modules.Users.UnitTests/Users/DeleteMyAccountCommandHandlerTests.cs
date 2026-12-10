namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Users.DeleteMyAccount;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.IntegrationEvents;

public class DeleteMyAccountCommandHandlerTests
{
    private readonly FakeAccountRepository _accounts = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeIdentityProviderClient _identity;
    private readonly FakeEventOutbox _outbox;

    public DeleteMyAccountCommandHandlerTests()
    {
        _identity = new FakeIdentityProviderClient(_unitOfWork);
        _outbox = new FakeEventOutbox(_unitOfWork);
    }

    [Fact]
    public async Task Handle_RemovesTheOwnAccountEverywhereAndAnnouncesTheDeletion()
    {
        _accounts.Add(_currentUser.UserId);

        var result = await Handler().Handle(new DeleteMyAccountCommand(), default);

        Assert.True(result.IsSuccess);
        Assert.Contains(_currentUser.UserId, _identity.DeletedAccounts);
        Assert.Empty(_accounts.Accounts);
        Assert.Equal(_currentUser.UserId, Assert.Single(_outbox.Events.OfType<UserDeletedIntegrationEvent>()).UserId);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_TouchesNoOtherAccount()
    {
        var other = _accounts.Add(Guid.NewGuid());
        _accounts.Add(_currentUser.UserId);

        await Handler().Handle(new DeleteMyAccountCommand(), default);

        Assert.Equal(other, Assert.Single(_accounts.Accounts));
        Assert.DoesNotContain(other.Id, _identity.DeletedAccounts);
    }

    [Fact]
    public async Task Handle_WhenTheLocalCopyIsMissing_StillDeletesEverywhere()
    {
        var result = await Handler().Handle(new DeleteMyAccountCommand(), default);

        Assert.True(result.IsSuccess);
        Assert.Contains(_currentUser.UserId, _identity.DeletedAccounts);
        Assert.Single(_outbox.Events.OfType<UserDeletedIntegrationEvent>());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenKeycloakFails_KeepsTheAccount()
    {
        _accounts.Add(_currentUser.UserId);
        _identity.Failure = Result.Failure(AccountErrors.IdentityUnavailable);

        var result = await Handler().Handle(new DeleteMyAccountCommand(), default);

        Assert.Equal(AccountErrors.IdentityUnavailable, result.Error);
        Assert.Single(_accounts.Accounts);
        Assert.Empty(_outbox.Events);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private DeleteMyAccountCommandHandler Handler() =>
        new(_unitOfWork, _accounts, _identity, _currentUser, _outbox, new FakeClock());
}
