namespace Visanion.Modules.Documents.UnitTests.DocumentChecks;

using Visanion.Modules.Documents.Application.Abstractions.Auditing;
using Visanion.Modules.Documents.Application.DocumentChecks.ViewUserDocumentCheck;
using Visanion.Modules.Documents.Domain.DocumentChecks;

public class ViewUserDocumentCheckCommandHandlerTests
{
    private readonly FakeDocumentCheckRepository _checks = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeAuditLog _auditLog;
    private readonly FakeDbConnectionFactory _database;

    public ViewUserDocumentCheckCommandHandlerTests()
    {
        _auditLog = new FakeAuditLog(_unitOfWork);
        _database = new FakeDbConnectionFactory(_unitOfWork);
    }

    [Fact]
    public async Task Handle_RecordsTheViewForTheOwnerAndSavesItBeforeReading()
    {
        var ownerId = Guid.NewGuid();
        var check = DocumentCheck.Request(ownerId, "US", "F-1", "en", [Guid.NewGuid()], TestData.UploadedOnUtc);
        _checks.Insert(check);

        await Assert.ThrowsAsync<DatabaseReachedException>(() =>
            Handler().Handle(new ViewUserDocumentCheckCommand(check.Id), default));

        Assert.Equal((ownerId, AuditedResources.DocumentCheck, check.Id), Assert.Single(_auditLog.Views));
        Assert.Equal(1, _database.SaveCountWhenOpened);
    }

    [Fact]
    public async Task Handle_WhenTheCheckDoesNotExist_ReportsNotFoundWithoutAuditing()
    {
        var result = await Handler().Handle(new ViewUserDocumentCheckCommand(Guid.NewGuid()), default);

        Assert.Equal(DocumentCheckErrors.NotFound, result.Error);
        Assert.Empty(_auditLog.Views);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private ViewUserDocumentCheckCommandHandler Handler() => new(_unitOfWork, _checks, _auditLog, _database);
}
