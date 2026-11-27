namespace Visanion.Modules.Documents.UnitTests.Documents;

using Visanion.Common.Application.Files;
using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Documents.Application.Documents.PurgeExpiredDocumentFiles;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.ExtractedFields;

public class PurgeExpiredDocumentFilesCommandHandlerTests
{
    private readonly FakeDocumentRepository _documents = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeFileStorage _storage = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_DeletesExpiredFilesAndKeepsWhatWasRead()
    {
        var expired = _documents.AddReady(Guid.NewGuid(), DocumentKind.Passport, (DocumentField.FullName, "Aziz Karimov"));
        var fresh = _documents.AddPending(Guid.NewGuid());
        Store(expired);
        Store(fresh);
        _clock.UtcNow = expired.FileExpiresOnUtc.AddMinutes(1);
        fresh.FileExpiresOnUtc = _clock.UtcNow.AddDays(1);

        var result = await Handle();

        Assert.True(result.IsSuccess);
        Assert.False(expired.HasFile);
        Assert.Equal(_clock.UtcNow, expired.FileDeletedOnUtc);
        Assert.Single(expired.Fields);
        Assert.True(fresh.HasFile);
        Assert.Equal([fresh.StorageKey], _storage.Files.Keys);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WithNothingExpired_DoesNotSave()
    {
        Store(_documents.AddPending(Guid.NewGuid()));

        await Handle();

        Assert.Single(_storage.Files);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private void Store(Document document) =>
        _storage.Files[document.StorageKey] = new StoredFile(TestData.Pdf, "application/pdf");

    private Task<Result> Handle() =>
        new PurgeExpiredDocumentFilesCommandHandler(_unitOfWork, _documents, _storage, _clock, TestData.Options())
            .Handle(new PurgeExpiredDocumentFilesCommand(), default);
}
