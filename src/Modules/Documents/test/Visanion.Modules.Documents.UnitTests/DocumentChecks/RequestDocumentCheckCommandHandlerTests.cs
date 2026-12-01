namespace Visanion.Modules.Documents.UnitTests.DocumentChecks;

using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Documents.Application.Abstractions.Billing;
using Visanion.Modules.Documents.Application.DocumentChecks.RequestDocumentCheck;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.ExtractedFields;
using Visanion.Modules.Documents.IntegrationEvents;

public class RequestDocumentCheckCommandHandlerTests
{
    private readonly FakeDocumentRepository _documents = new();
    private readonly FakeDocumentCheckRepository _checks = new();
    private readonly FakeDocumentUsageRepository _usages = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeUsersService _users = new();
    private readonly FakeBillingService _billing = new();
    private readonly FakeCatalogService _catalog = new();
    private readonly FakeClock _clock = new();
    private readonly FakeEventOutbox _outbox;

    public RequestDocumentCheckCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
        _users.UsersWithConsent.Add(_currentUser.UserId);
    }

    [Fact]
    public async Task Handle_QueuesACheckOfTheReadDocumentsForTheVisa()
    {
        var passport = _documents.AddReady(_currentUser.UserId, DocumentKind.Passport, (DocumentField.FullName, "Aziz Karimov"));
        _documents.AddPending(_currentUser.UserId);
        _documents.AddReady(Guid.NewGuid(), DocumentKind.Passport);

        var result = await Handle();

        Assert.True(result.IsSuccess);
        var check = Assert.Single(_checks.Checks);
        Assert.Equal(result.Data, check.Id);
        Assert.Equal(DocumentCheckStatus.Pending, check.Status);
        Assert.Equal([passport.Id], check.DocumentIds);
        Assert.Equal("uz", check.Language);
        Assert.Single(_outbox.Events.OfType<DocumentCheckRequestedIntegrationEvent>());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WithoutReadDocuments_ReportsNoReadyDocuments()
    {
        _documents.AddPending(_currentUser.UserId);

        var result = await Handle();

        Assert.Equal(DocumentCheckErrors.NoReadyDocuments, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WithoutAPaidPlan_AllowsTheFreeCheck()
    {
        _documents.AddReady(_currentUser.UserId, DocumentKind.Passport);
        _billing.Allowance = new DocumentAllowance(false, 2, 1, 1, 1);

        var result = await Handle();

        Assert.True(result.IsSuccess);
        Assert.Equal(1, _usages.Of(_currentUser.UserId)!.ChecksUsed);
    }

    [Fact]
    public async Task Handle_WithoutAPaidPlan_WhenTheFreeCheckIsUsed_ReportsFreeCheckUsed()
    {
        _documents.AddReady(_currentUser.UserId, DocumentKind.Passport);
        _billing.Allowance = new DocumentAllowance(false, 2, 1, 1, 1);
        _usages.Add(_currentUser.UserId, checksUsed: 1);

        var result = await Handle();

        Assert.Equal(DocumentCheckErrors.FreeCheckUsed, result.Error);
        Assert.Empty(_checks.Checks);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WithoutAPaidPlanOrFreeChecks_ReportsPaidPlanRequired()
    {
        _documents.AddReady(_currentUser.UserId, DocumentKind.Passport);
        _billing.Allowance = new DocumentAllowance(false, 2, 1, 0, 0);

        var result = await Handle();

        Assert.Equal(DocumentErrors.PaidPlanRequired, result.Error);
    }

    [Fact]
    public async Task Handle_WhenACheckIsPending_ReportsAlreadyPending()
    {
        _documents.AddReady(_currentUser.UserId, DocumentKind.Passport);
        await Handle();

        var result = await Handle();

        Assert.Equal(DocumentCheckErrors.AlreadyPending, result.Error);
        Assert.Single(_checks.Checks);
    }

    [Fact]
    public async Task Handle_WhenTodaysChecksAreUsed_ReportsDailyLimitReached()
    {
        var passport = _documents.AddReady(_currentUser.UserId, DocumentKind.Passport);
        var done = DocumentCheck.Request(_currentUser.UserId, "US", "F-1", "uz", [passport.Id], _clock.UtcNow);
        done.Complete(TestData.CheckPromptVersionId, RiskLevel.Low, "Consistent.", [], _clock.UtcNow);
        _checks.Insert(done);

        var result = await Handle();

        Assert.Equal(DocumentCheckErrors.DailyLimitReached, result.Error);
    }

    [Fact]
    public async Task Handle_WhenTheVisaHasNoCheckPrompt_ReportsUnavailable()
    {
        _documents.AddReady(_currentUser.UserId, DocumentKind.Passport);
        _catalog.HasCheckPrompt = false;

        var result = await Handle();

        Assert.Equal(DocumentCheckErrors.Unavailable, result.Error);
        Assert.Empty(_checks.Checks);
    }

    private Task<Result<Guid>> Handle() =>
        new RequestDocumentCheckCommandHandler(
            _unitOfWork,
            _checks,
            _documents,
            _usages,
            _currentUser,
            _users,
            _billing,
            _catalog,
            _outbox,
            _clock,
            new FakeTimeZoneContext { TodayDate = DateOnly.FromDateTime(_clock.UtcNow) })
            .Handle(new RequestDocumentCheckCommand("US", "F-1", "uz"), default);
}
