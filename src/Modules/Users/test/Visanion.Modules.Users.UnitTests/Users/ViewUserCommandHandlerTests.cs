namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Modules.Users.Application.Abstractions.Auditing;
using Visanion.Modules.Users.Application.Users.ViewUser;
using Visanion.Modules.Users.Domain.Accounts;

public class ViewUserCommandHandlerTests
{
    private readonly FakeAccountRepository _accounts = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeIdentityProviderClient _identity;
    private readonly FakeAuditLog _auditLog;
    private readonly FakeDbConnectionFactory _database;

    public ViewUserCommandHandlerTests()
    {
        _identity = new FakeIdentityProviderClient(_unitOfWork);
        _auditLog = new FakeAuditLog(_unitOfWork);
        _database = new FakeDbConnectionFactory(_unitOfWork);
    }

    [Fact]
    public async Task Handle_RecordsTheViewAndSavesItBeforeReadingTheUser()
    {
        var account = _accounts.Add(Guid.NewGuid());

        await Assert.ThrowsAsync<DatabaseReachedException>(() => Handler().Handle(new ViewUserCommand(account.Id), default));

        Assert.Equal((account.Id, AuditedResources.User, account.Id), Assert.Single(_auditLog.Views));
        Assert.Equal(1, _database.SaveCountWhenOpened);
    }

    [Fact]
    public async Task Handle_WhenTheAccountDoesNotExist_ReportsNotFoundWithoutAuditing()
    {
        var result = await Handler().Handle(new ViewUserCommand(Guid.NewGuid()), default);

        Assert.Equal(AccountErrors.NotFound, result.Error);
        Assert.Empty(_auditLog.Views);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private ViewUserCommandHandler Handler() => new(_unitOfWork, _accounts, _identity, _auditLog, _database);
}
