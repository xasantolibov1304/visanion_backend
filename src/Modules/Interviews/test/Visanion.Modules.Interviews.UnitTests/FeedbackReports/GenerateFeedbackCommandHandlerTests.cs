namespace Visanion.Modules.Interviews.UnitTests.FeedbackReports;

using Visanion.Common.Application.Ai;
using Visanion.Modules.Interviews.Application.Abstractions.Documents;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.FeedbackReports.GenerateFeedback;
using Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.IntegrationEvents;

public class GenerateFeedbackCommandHandlerTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeFeedbackReportRepository _feedbackReports = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeUsersService _users = new();
    private readonly FakeCatalogService _catalog = new();
    private readonly FakeDocumentsService _documents = new();
    private readonly FakeLanguageModel _model = new();
    private readonly FakeClock _clock = new();
    private readonly FakeEventOutbox _outbox;
    private readonly Interview _interview;
    private readonly FeedbackReport _report;

    public GenerateFeedbackCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
        _interview = _interviews.AddInProgress(Guid.NewGuid());
        _interview.SubmitAnswer("To study data science.", _clock.UtcNow);
        _interview.Finish(_clock.UtcNow);
        _users.AddProfile(_interview.UserId);
        _report = FeedbackReport.Request(_interview, _clock.UtcNow);
        _feedbackReports.Insert(_report);
        _model.Script = Reply(FeedbackJson.Valid);
    }

    [Fact]
    public async Task Handle_WritesTheReportFromTheModelOutput()
    {
        var result = await Handle();

        Assert.True(result.IsSuccess);
        Assert.Equal(FeedbackStatus.Ready, _report.Status);
        Assert.Equal(72, _report.OverallScore);
        Assert.Equal(RiskLevel.Medium, _report.RiskLevel);
        Assert.Equal(TestData.FeedbackPromptVersionId, _report.PromptVersionId);
        Assert.Equal(2, _report.Criteria.Count);
        Assert.Single(_report.AnswerReviews);
        Assert.Single(_outbox.Events.OfType<AiUsageRecordedIntegrationEvent>());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_SendsTheTranscriptAsAUserMessageWithTheSchema()
    {
        await Handle();

        var request = Assert.Single(_model.Requests);
        Assert.Equal(ModelTier.Strong, request.Tier);
        Assert.Equal(FeedbackDraftSchema.Json, request.OutputJsonSchema);
        Assert.Equal("Feedback in uz for F-1", request.SystemPrompt);
        var transcript = Assert.Single(request.Messages).Text;
        Assert.Contains("<answer>To study data science.</answer>", transcript);
        Assert.Contains("<turn number=\"1\">", transcript);
    }

    [Fact]
    public async Task Handle_SendsTheDocumentFactsWithTheTranscript()
    {
        _documents.Documents.Add(new ApplicantDocument("AdmissionLetter", [new ApplicantDocumentFact("ProgramName", "Data <Science>")]));

        await Handle();

        var text = Assert.Single(Assert.Single(_model.Requests).Messages).Text;
        Assert.StartsWith("<applicant_documents>\n<document kind=\"AdmissionLetter\">", text);
        Assert.Contains("<fact name=\"ProgramName\">Data &lt;Science&gt;</fact>", text);
        Assert.Contains("<transcript>", text);
    }

    [Fact]
    public async Task Handle_WhenTheReportIsReady_DoesNothing()
    {
        await Handle();

        var result = await Handle();

        Assert.True(result.IsSuccess);
        Assert.Single(_model.Requests);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WithAnEarlierReport_WritesOnlyThePendingOne()
    {
        _report.Fail(FeedbackReportErrors.ModelOutputInvalid.Code, _clock.UtcNow);
        var regenerated = FeedbackReport.Request(_interview, _clock.UtcNow.AddDays(1), Guid.NewGuid());
        _feedbackReports.Insert(regenerated);

        var result = await Handle();

        Assert.True(result.IsSuccess);
        Assert.Equal(FeedbackStatus.Ready, regenerated.Status);
        Assert.Equal(FeedbackStatus.Failed, _report.Status);
        Assert.Single(_model.Requests);
    }

    [Fact]
    public async Task Handle_WhenTheFirstOutputIsInvalid_AsksOnceMore()
    {
        var model = new SequencedLanguageModel(Reply("not json"), Reply(FeedbackJson.Valid));

        var result = await Handle(model);

        Assert.True(result.IsSuccess);
        Assert.Equal(FeedbackStatus.Ready, _report.Status);
        Assert.Equal(2, _outbox.Events.OfType<AiUsageRecordedIntegrationEvent>().Count());
    }

    [Fact]
    public async Task Handle_WhenBothOutputsAreInvalid_FailsTheReport()
    {
        var model = new SequencedLanguageModel(Reply("{}"), Reply("{}"));

        var result = await Handle(model);

        Assert.True(result.IsSuccess);
        Assert.Equal(FeedbackStatus.Failed, _report.Status);
        Assert.Equal(FeedbackReportErrors.ModelOutputInvalid.Code, _report.FailureCode);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheModelIsUnavailable_AsksTheOutboxToRetryUntilTheLimit()
    {
        _model.Script = [ModelChunk.Failed(AiErrors.ProviderUnavailable)];

        var first = await Handle();

        Assert.Equal(FeedbackReportErrors.ModelUnavailable, first.Error);
        Assert.Equal(FeedbackStatus.Pending, _report.Status);

        var second = await Handle();

        Assert.True(second.IsSuccess);
        Assert.Equal(FeedbackStatus.Failed, _report.Status);
        Assert.Equal(2, _report.AttemptCount);
    }

    [Fact]
    public async Task Handle_WhenAiConsentWasWithdrawn_FailsWithoutCallingTheModel()
    {
        _users.AddProfile(_interview.UserId, hasConsent: false);

        var result = await Handle();

        Assert.True(result.IsSuccess);
        Assert.Equal(FeedbackStatus.Failed, _report.Status);
        Assert.Equal(InterviewErrors.ConsentMissing.Code, _report.FailureCode);
        Assert.Empty(_model.Requests);
    }

    [Fact]
    public async Task Handle_WhenThereIsNoReport_DoesNothing()
    {
        var result = await Handler(_model).Handle(new GenerateFeedbackCommand(Guid.NewGuid()), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(_model.Requests);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private static List<ModelChunk> Reply(string text) => [ModelChunk.Text(text), ModelChunk.Completed(FakeLanguageModel.Usage)];

    private Task<Visanion.Common.Domain.Result> Handle(ILanguageModel? model = null) =>
        Handler(model ?? _model).Handle(new GenerateFeedbackCommand(_interview.Id), default);

    private GenerateFeedbackCommandHandler Handler(ILanguageModel model) =>
        new(
            _unitOfWork,
            _feedbackReports,
            _interviews,
            new FeedbackRequestBuilder(_catalog, _users, _documents, TestData.Options()),
            model,
            _outbox,
            _clock,
            TestData.Options());

    private sealed class SequencedLanguageModel(params List<ModelChunk>[] replies) : ILanguageModel
    {
        private int _next;

        public Task<Visanion.Common.Domain.Result<ModelReply>> CompleteAsync(
            ModelRequest request,
            CancellationToken cancellationToken = default) =>
            ModelReplies.CollectAsync(StreamAsync(request, cancellationToken), cancellationToken);

        public IAsyncEnumerable<ModelChunk> StreamAsync(ModelRequest request, CancellationToken cancellationToken = default) =>
            replies[_next++].ToAsyncEnumerable();
    }
}
