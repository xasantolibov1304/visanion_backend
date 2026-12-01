namespace Visanion.Modules.Documents.UnitTests.Documents;

using Visanion.Common.Application.Ai;
using Visanion.Common.Application.Files;
using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Documents.Application.Documents.AnalyzeDocument;
using Visanion.Modules.Documents.Application.Documents.Prompts;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.ExtractedFields;
using Visanion.Modules.Documents.IntegrationEvents;

public class AnalyzeDocumentCommandHandlerTests
{
    private const string ValidJson =
        """
        {"kindMatches":true,"fields":[
          {"field":"FullName","value":" Aziz Karimov "},
          {"field":"DocumentNumber","value":"FA 1234567"},
          {"field":"ExpiryDate","value":""}
        ]}
        """;

    private readonly FakeDocumentRepository _documents = new();
    private readonly FakeDocumentUsageRepository _usages = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeUsersService _users = new();
    private readonly FakeCatalogService _catalog = new();
    private readonly FakeFileStorage _storage = new();
    private readonly FakeLanguageModel _model = new();
    private readonly FakeClock _clock = new();
    private readonly FakeEventOutbox _outbox;
    private readonly Document _document;

    public AnalyzeDocumentCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
        _document = _documents.AddPending(Guid.NewGuid());
        _users.UsersWithConsent.Add(_document.UserId);
        _storage.Files[_document.StorageKey] = new StoredFile(TestData.Pdf, "application/pdf");
    }

    [Fact]
    public async Task Handle_StoresTheFieldsReadByTheModel()
    {
        _model.Enqueue(TestData.Reply(ValidJson));

        var result = await Handle();

        Assert.True(result.IsSuccess);
        Assert.Equal(DocumentStatus.Ready, _document.Status);
        Assert.Equal(TestData.ExtractionPromptVersionId, _document.PromptVersionId);
        Assert.True(_document.KindMatches);
        Assert.Equal(2, _document.Fields.Count);
        Assert.Equal("Aziz Karimov", Field(DocumentField.FullName));
        Assert.Single(_outbox.Events.OfType<AiUsageRecordedIntegrationEvent>());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_KeepsOnlyTheLastFourCharactersOfADocumentNumber()
    {
        _model.Enqueue(TestData.Reply(ValidJson));

        await Handle();

        Assert.Equal("4567", Field(DocumentField.DocumentNumber));
    }

    [Fact]
    public async Task Handle_SendsTheFileAsAnAttachmentWithTheSchema()
    {
        _model.Enqueue(TestData.Reply(ValidJson));

        await Handle();

        var request = Assert.Single(_model.Requests);
        Assert.Equal(ModelTier.Strong, request.Tier);
        Assert.Equal(ExtractionDraftSchema.Json, request.OutputJsonSchema);
        Assert.Equal("Read the Passport for F-1 in US.", request.SystemPrompt);
        var message = Assert.Single(request.Messages);
        Assert.Equal("<document kind=\"passport\" />", message.Text);
        var attachment = Assert.Single(message.AttachedFiles);
        Assert.Equal(TestData.Pdf, attachment.Content);
        Assert.Equal("application/pdf", attachment.ContentType);
    }

    [Fact]
    public async Task Handle_WhenTheDocumentIsAlreadyRead_DoesNothing()
    {
        _model.Enqueue(TestData.Reply(ValidJson));
        await Handle();

        var result = await Handle();

        Assert.True(result.IsSuccess);
        Assert.Single(_model.Requests);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheOutputIsInvalidTwice_FailsTheDocument()
    {
        _model.Enqueue(TestData.Reply("not json"), TestData.Reply("{\"kindMatches\":true,\"fields\":[{\"field\":\"Unknown\",\"value\":\"x\"}]}"));

        var result = await Handle();

        Assert.True(result.IsSuccess);
        Assert.Equal(DocumentStatus.Failed, _document.Status);
        Assert.Equal(DocumentErrors.ModelOutputInvalid.Code, _document.FailureCode);
        Assert.Equal(2, _outbox.Events.OfType<AiUsageRecordedIntegrationEvent>().Count());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheModelIsUnavailable_KeepsTheDocumentPendingForARetry()
    {
        IReadOnlyList<ModelChunk> failure = [ModelChunk.Failed(AiErrors.ProviderUnavailable)];
        _model.Enqueue(failure);

        var result = await Handle();

        Assert.Equal(DocumentErrors.ModelUnavailable, result.Error);
        Assert.Equal(DocumentStatus.Pending, _document.Status);
        Assert.Equal(1, _document.AttemptCount);
    }

    [Fact]
    public async Task Handle_WhenConsentWasWithdrawn_FailsWithoutCallingTheModel()
    {
        _users.UsersWithConsent.Clear();

        var result = await Handle();

        Assert.True(result.IsSuccess);
        Assert.Equal(DocumentStatus.Failed, _document.Status);
        Assert.Equal(DocumentErrors.ConsentMissing.Code, _document.FailureCode);
        Assert.Empty(_model.Requests);
    }

    [Fact]
    public async Task Handle_WhenTheFileIsGone_FailsWithoutCallingTheModel()
    {
        _storage.Files.Clear();

        await Handle();

        Assert.Equal(DocumentStatus.Failed, _document.Status);
        Assert.Equal(DocumentErrors.FileDeleted.Code, _document.FailureCode);
        Assert.Empty(_model.Requests);
    }

    [Fact]
    public async Task Handle_WhenTheDocumentFails_GivesTheUploadBack()
    {
        var usage = _usages.Add(_document.UserId, uploadsUsed: 1);
        _storage.Files.Clear();

        await Handle();

        Assert.Equal(0, usage.UploadsUsed);
    }

    [Fact]
    public async Task Handle_WhenTheModelIsUnavailableButRetriesRemain_KeepsTheUploadCounted()
    {
        var usage = _usages.Add(_document.UserId, uploadsUsed: 1);
        IReadOnlyList<ModelChunk> failure = [ModelChunk.Failed(AiErrors.ProviderUnavailable)];
        _model.Enqueue(failure);

        await Handle();

        Assert.Equal(1, usage.UploadsUsed);
    }

    [Fact]
    public async Task Handle_WhenTheDocumentTypeWasDeleted_NamesItByItsCode()
    {
        _catalog.DocumentTypes.Remove("passport");
        _model.Enqueue(TestData.Reply(ValidJson));

        await Handle();

        Assert.Equal("Read the passport for F-1 in US.", Assert.Single(_model.Requests).SystemPrompt);
    }

    private string Field(DocumentField field) => _document.Fields.Single(extracted => extracted.Field == field).Value;

    private Task<Result> Handle() =>
        new AnalyzeDocumentCommandHandler(
            _unitOfWork,
            _documents,
            _usages,
            _users,
            new ExtractionRequestBuilder(_catalog, _storage, TestData.Options()),
            _model,
            _outbox,
            _clock,
            TestData.Options()).Handle(new AnalyzeDocumentCommand(_document.Id), default);
}
