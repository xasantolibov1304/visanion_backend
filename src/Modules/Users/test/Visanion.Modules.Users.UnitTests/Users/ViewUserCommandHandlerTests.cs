namespace Visanion.Modules.Users.UnitTests.Users;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Application.Abstractions.Auditing;
using Visanion.Modules.Users.Application.Accounts;
using Visanion.Modules.Users.Application.Users.ViewUser;

public class ViewUserCommandHandlerTests
{
    private readonly FakeIdentityProvider _identityProvider = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeAuditLog _auditLog;
    private readonly FakeDbConnectionFactory _database;

    public ViewUserCommandHandlerTests()
    {
        _auditLog = new FakeAuditLog(_unitOfWork);
        _database = new FakeDbConnectionFactory(_unitOfWork);
    }

    [Fact]
    public async Task Handle_RecordsTheViewAndSavesItBeforeReadingTheUser()
    {
        var userId = Guid.NewGuid();
        _identityProvider.AccountIds.Add(userId);

        await Assert.ThrowsAsync<DatabaseReachedException>(() => Handler().Handle(new ViewUserCommand(userId), default));

        Assert.Equal((userId, AuditedResources.User, userId), Assert.Single(_auditLog.Views));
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

    private ViewUserCommandHandler Handler() =>
        new(_unitOfWork, _identityProvider, _auditLog, _database, new FakeClock());
}
