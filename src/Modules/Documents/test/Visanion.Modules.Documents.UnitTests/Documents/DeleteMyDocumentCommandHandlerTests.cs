namespace Visanion.Modules.Documents.UnitTests.Documents;

using Visanion.Common.Application.Files;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Documents.DeleteMyDocument;
using Visanion.Modules.Documents.Domain.Documents;

public class DeleteMyDocumentCommandHandlerTests
{
    private readonly FakeDocumentRepository _documents = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeFileStorage _storage = new();

    [Fact]
    public async Task Handle_DeletesTheDocumentAndItsFile()
    {
        var document = _documents.AddPending(_currentUser.UserId);
        _storage.Files[document.StorageKey] = new StoredFile(TestData.Pdf, "application/pdf");

        var result = await Handle(document.Id);

        Assert.True(result.IsSuccess);
        Assert.Empty(_documents.Documents);
        Assert.Empty(_storage.Files);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserOwnsIt_ReportsNotFound()
    {
        var document = _documents.AddPending(Guid.NewGuid());
        _storage.Files[document.StorageKey] = new StoredFile(TestData.Pdf, "application/pdf");

        var result = await Handle(document.Id);

        Assert.Equal(DocumentErrors.NotFound, result.Error);
        Assert.Single(_documents.Documents);
        Assert.Single(_storage.Files);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private Task<Result> Handle(Guid documentId) =>
        new DeleteMyDocumentCommandHandler(_unitOfWork, _documents, _currentUser, _storage)
            .Handle(new DeleteMyDocumentCommand(documentId), default);
}
