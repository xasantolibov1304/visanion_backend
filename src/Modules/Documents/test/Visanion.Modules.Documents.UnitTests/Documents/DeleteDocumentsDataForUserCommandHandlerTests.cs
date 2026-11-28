namespace Visanion.Modules.Documents.UnitTests.Documents;

using Visanion.Common.Application.Files;
using Visanion.Modules.Documents.Application.Documents.DeleteDocumentsDataForUser;
using Visanion.Modules.Documents.Domain.DocumentChecks;

public class DeleteDocumentsDataForUserCommandHandlerTests
{
    private readonly FakeDocumentRepository _documents = new();
    private readonly FakeDocumentCheckRepository _checks = new();
    private readonly FakeFileStorage _storage = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    [Fact]
    public async Task Handle_DeletesTheUsersFilesDocumentsAndChecksOnly()
    {
        var userId = Guid.NewGuid();
        var mine = _documents.AddPending(userId);
        var theirs = _documents.AddPending(Guid.NewGuid());
        _storage.Files[mine.StorageKey] = new StoredFile([1], "application/pdf");
        _storage.Files[theirs.StorageKey] = new StoredFile([1], "application/pdf");
        _checks.Insert(DocumentCheck.Request(userId, "US", "F-1", "en", [mine.Id], TestData.UploadedOnUtc));

        var result = await Handler().Handle(new DeleteDocumentsDataForUserCommand(userId), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(theirs, Assert.Single(_documents.Documents));
        Assert.Empty(_checks.Checks);
        Assert.Equal([theirs.StorageKey], _storage.Files.Keys);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenRunTwice_Succeeds()
    {
        var userId = Guid.NewGuid();
        _documents.AddPending(userId);

        await Handler().Handle(new DeleteDocumentsDataForUserCommand(userId), default);
        var result = await Handler().Handle(new DeleteDocumentsDataForUserCommand(userId), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(_documents.Documents);
    }

    private DeleteDocumentsDataForUserCommandHandler Handler() => new(_unitOfWork, _documents, _checks, _storage);
}
