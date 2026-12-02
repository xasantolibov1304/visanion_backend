namespace Visanion.Modules.Documents.UnitTests.Documents;

using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Documents.Application.Abstractions.Billing;
using Visanion.Modules.Documents.Application.Documents.UploadDocument;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.IntegrationEvents;

public class UploadDocumentCommandHandlerTests
{
    private readonly FakeDocumentRepository _documents = new();
    private readonly FakeDocumentUsageRepository _usages = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeUsersService _users = new();
    private readonly FakeBillingService _billing = new();
    private readonly FakeCatalogService _catalog = new();
    private readonly FakeFileStorage _storage = new();
    private readonly FakeClock _clock = new();
    private readonly FakeEventOutbox _outbox;

    public UploadDocumentCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
        _users.UsersWithConsent.Add(_currentUser.UserId);
    }

    [Fact]
    public async Task Handle_StoresTheFileAndQueuesTheAnalysis()
    {
        var result = await Handle(Command());

        Assert.True(result.IsSuccess);
        var document = Assert.Single(_documents.Documents);
        Assert.Equal(result.Data, document.Id);
        Assert.Equal(_currentUser.UserId, document.UserId);
        Assert.Equal(DocumentStatus.Pending, document.Status);
        Assert.Equal("passport.pdf", document.FileName);
        Assert.Equal(_clock.UtcNow.AddDays(30), document.FileExpiresOnUtc);
        Assert.True(_storage.Files.ContainsKey(document.StorageKey));
        var uploaded = Assert.Single(_outbox.Events.OfType<DocumentUploadedIntegrationEvent>());
        Assert.Equal(document.Id, uploaded.DocumentId);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_NormalizesTheContentType()
    {
        await Handle(Command("image/jpg"));

        Assert.Equal("image/jpeg", Assert.Single(_documents.Documents).ContentType);
    }

    [Fact]
    public async Task Handle_WithoutAiConsent_ReportsConsentMissing()
    {
        _users.UsersWithConsent.Clear();

        var result = await Handle(Command());

        Assert.Equal(DocumentErrors.ConsentMissing, result.Error);
        AssertNothingStored();
    }

    [Fact]
    public async Task Handle_CountsTheUploadForTheUser()
    {
        await Handle(Command());

        Assert.Equal(1, _usages.Of(_currentUser.UserId)!.UploadsUsed);
    }

    [Fact]
    public async Task Handle_WithoutAPaidPlan_AllowsTheFreeUpload()
    {
        _billing.Allowance = new DocumentAllowance(false, 2, 1, 1, 1);

        var result = await Handle(Command());

        Assert.True(result.IsSuccess);
        Assert.Equal(1, _usages.Of(_currentUser.UserId)!.UploadsUsed);
    }

    [Fact]
    public async Task Handle_WithoutAPaidPlan_WhenTheFreeUploadIsUsed_ReportsFreeUploadUsed()
    {
        _billing.Allowance = new DocumentAllowance(false, 2, 1, 1, 1);
        _usages.Add(_currentUser.UserId, uploadsUsed: 1);

        var result = await Handle(Command());

        Assert.Equal(DocumentErrors.FreeUploadUsed, result.Error);
        AssertNothingStored();
    }

    [Fact]
    public async Task Handle_WithoutAPaidPlan_WhenTheFreeUploadWasDeleted_StillReportsItUsed()
    {
        _billing.Allowance = new DocumentAllowance(false, 2, 1, 1, 1);
        await Handle(Command());
        _documents.Remove(Assert.Single(_documents.Documents));

        var result = await Handle(Command());

        Assert.Equal(DocumentErrors.FreeUploadUsed, result.Error);
    }

    [Fact]
    public async Task Handle_WithoutAPaidPlanOrFreeUploads_ReportsPaidPlanRequired()
    {
        _billing.Allowance = new DocumentAllowance(false, 2, 1, 0, 0);

        var result = await Handle(Command());

        Assert.Equal(DocumentErrors.PaidPlanRequired, result.Error);
        AssertNothingStored();
    }

    [Fact]
    public async Task Handle_WhenTodaysUploadsAreUsed_ReportsDailyLimitReached()
    {
        _documents.AddPending(_currentUser.UserId);
        _documents.AddPending(_currentUser.UserId);

        var result = await Handle(Command());

        Assert.Equal(DocumentErrors.DailyLimitReached, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_DoesNotCountFailedUploadsAgainstTheLimit()
    {
        _documents.AddPending(_currentUser.UserId).Fail("Document.ModelUnavailable", _clock.UtcNow);
        _documents.AddPending(_currentUser.UserId, kind: "i20-form");

        var result = await Handle(Command());

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_WhenASingleFileTypeIsAlreadyUploaded_ReportsKindAlreadyUploaded()
    {
        _documents.AddPending(_currentUser.UserId);

        var result = await Handle(Command());

        Assert.Equal(DocumentErrors.KindAlreadyUploaded, result.Error);
        Assert.Single(_documents.Documents);
        Assert.Empty(_storage.Files);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheSingleFileUploadFailed_AllowsANewFile()
    {
        _documents.AddPending(_currentUser.UserId).Fail("Document.ModelUnavailable", _clock.UtcNow);

        var result = await Handle(Command());

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_WhenTheSameFileTypeIsForAnotherVisa_AllowsIt()
    {
        _documents.AddPending(_currentUser.UserId, visaTypeCode: "B1/B2");

        var result = await Handle(Command());

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_WhenTheTypeAllowsSeveralFiles_StoresAnotherOne()
    {
        _documents.AddPending(_currentUser.UserId, kind: "financial-documents");

        var result = await Handle(Command() with { Kind = "financial-documents" });

        Assert.True(result.IsSuccess);
        Assert.Equal(2, _documents.Documents.Count);
    }

    [Fact]
    public async Task Handle_WhenTheDocumentTypeIsNotInTheCatalog_ReportsKindUnknown()
    {
        var result = await Handle(Command() with { Kind = "unknown-paper" });

        Assert.Equal(DocumentErrors.KindUnknown, result.Error);
        AssertNothingStored();
    }

    [Fact]
    public async Task Handle_WhenTheVisaHasNoExtractionPrompt_ReportsAnalysisUnavailable()
    {
        _catalog.HasExtractionPrompt = false;

        var result = await Handle(Command());

        Assert.Equal(DocumentErrors.AnalysisUnavailable, result.Error);
        AssertNothingStored();
    }

    private void AssertNothingStored()
    {
        Assert.Empty(_documents.Documents);
        Assert.Empty(_storage.Files);
        Assert.Empty(_outbox.Events);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private static UploadDocumentCommand Command(string contentType = "application/pdf") =>
        new("US", "F-1", "passport", "  passport.pdf ", TestData.Pdf, contentType);

    private Task<Result<Guid>> Handle(UploadDocumentCommand command) =>
        new UploadDocumentCommandHandler(
            _unitOfWork,
            _documents,
            _usages,
            _currentUser,
            _users,
            _billing,
            _catalog,
            _storage,
            _outbox,
            _clock,
            new FakeTimeZoneContext { TodayDate = DateOnly.FromDateTime(_clock.UtcNow) },
            TestData.Options()).Handle(command, default);
}
