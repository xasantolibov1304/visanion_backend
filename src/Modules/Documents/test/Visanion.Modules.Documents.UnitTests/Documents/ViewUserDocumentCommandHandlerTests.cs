namespace Visanion.Modules.Documents.UnitTests.Documents;

using Visanion.Modules.Documents.Application.Abstractions.Auditing;
using Visanion.Modules.Documents.Application.Documents.ViewUserDocument;
using Visanion.Modules.Documents.Domain.Documents;

public class ViewUserDocumentCommandHandlerTests
{
    private readonly FakeDocumentRepository _documents = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeAuditLog _auditLog;
    private readonly FakeDbConnectionFactory _database;

    public ViewUserDocumentCommandHandlerTests()
    {
        _auditLog = new FakeAuditLog(_unitOfWork);
        _database = new FakeDbConnectionFactory(_unitOfWork);
    }

    [Fact]
    public async Task Handle_RecordsTheViewForTheOwnerAndSavesItBeforeReading()
    {
        var ownerId = Guid.NewGuid();
        var document = _documents.AddPending(ownerId);

        await Assert.ThrowsAsync<DatabaseReachedException>(() =>
            Handler().Handle(new ViewUserDocumentCommand(document.Id), default));

        Assert.Equal((ownerId, AuditedResources.Document, document.Id), Assert.Single(_auditLog.Views));
        Assert.Equal(1, _database.SaveCountWhenOpened);
    }

    [Fact]
    public async Task Handle_WhenTheDocumentDoesNotExist_ReportsNotFoundWithoutAuditing()
    {
        var result = await Handler().Handle(new ViewUserDocumentCommand(Guid.NewGuid()), default);

        Assert.Equal(DocumentErrors.NotFound, result.Error);
        Assert.Empty(_auditLog.Views);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private ViewUserDocumentCommandHandler Handler() => new(_unitOfWork, _documents, _auditLog, _database);
}
