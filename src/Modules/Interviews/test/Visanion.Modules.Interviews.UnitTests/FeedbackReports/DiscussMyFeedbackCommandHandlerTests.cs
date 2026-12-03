namespace Visanion.Modules.Interviews.UnitTests.FeedbackReports;

using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.Abstractions.Billing;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.FeedbackReports.DiscussMyFeedback;
using Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Domain.AnswerReviews;
using Visanion.Modules.Interviews.Domain.FeedbackCriteria;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.IntegrationEvents;

public class DiscussMyFeedbackCommandHandlerTests
{
    private const string Answer = "My father pays for everything.";

    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeFeedbackReportRepository _feedbackReports = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeUsersService _users = new();
    private readonly FakeCatalogService _catalog = new();
    private readonly FakeDocumentsService _documents = new();
    private readonly FakeBillingService _billing = new();
    private readonly FakeLiveConsul _consul = new();
    private readonly FakeFeedbackDiscussionChannel _channel = new();
    private readonly FakeEventOutbox _outbox = new(new FakeUnitOfWork());
    private readonly FakeClock _clock = new();

    public DiscussMyFeedbackCommandHandlerTests()
    {
        _users.AddProfile(_currentUser.UserId);
    }

    [Fact]
    public async Task Handle_GivesTheConsulTheTranscriptAndTheReportAsData()
    {
        var interview = FinishedInterview(_currentUser.UserId);
        var report = AddReadyReport(interview);

        await Handle(interview);

        var setup = _consul.Setup!;
        Assert.Equal(LiveSessionKind.FeedbackDiscussion, setup.Kind);
        Assert.True(setup.ConsulSpeaksFirst);
        Assert.Equal("Coach in uz for F-1", setup.SystemPrompt);
        Assert.DoesNotContain(Answer, setup.SystemPrompt);
        var context = Assert.Single(setup.History);
        Assert.Equal(ModelRole.User, context.Role);
        Assert.Contains($"<answer>{Answer}</answer>", context.Text);
        Assert.Contains("<feedback_report overall_score=\"64\" risk_level=\"Medium\">", context.Text);
        Assert.Contains("<answer_review turn=\"1\" flagged=\"true\">", context.Text);
        Assert.Equal(FeedbackDiscussionEvent.Ready(report.Id, sessionsLeft: 1, sessionMinutes: 5), _channel.Events[0]);
    }

    [Fact]
    public async Task Handle_CountsTheSessionBeforeTheConversationStarts()
    {
        var interview = FinishedInterview(_currentUser.UserId);
        AddReadyReport(interview);
        _consul.KeepsOpen = true;
        _channel.ApplicantLeaves = true;

        await Handle(interview);

        Assert.Equal(1, interview.FeedbackDiscussionsStarted);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenThePlanHasNoDiscussions_ReportsNotIncluded()
    {
        _billing.DiscussionAllowance = new FeedbackDiscussionAllowance(0, 0);
        var interview = FinishedInterview(_currentUser.UserId);
        AddReadyReport(interview);

        var result = await Handle(interview);

        Assert.Equal(InterviewErrors.FeedbackDiscussionNotIncluded, result.Error);
        Assert.Null(_consul.Setup);
    }

    [Fact]
    public async Task Handle_WhenEveryDiscussionIsUsed_ReportsLimitReached()
    {
        _billing.DiscussionAllowance = new FeedbackDiscussionAllowance(1, 5);
        var interview = FinishedInterview(_currentUser.UserId);
        interview.FeedbackDiscussionsStarted = 1;
        AddReadyReport(interview);

        var result = await Handle(interview);

        Assert.Equal(InterviewErrors.FeedbackDiscussionLimitReached, result.Error);
        Assert.Null(_consul.Setup);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheApplicantStaysSilentAfterTheConsulSpoke_EndsTheSession()
    {
        var interview = FinishedInterview(_currentUser.UserId);
        AddReadyReport(interview);
        _consul.KeepsOpen = true;
        _consul.Script.AddRange([LiveConsulEvent.ConsulText("Any questions?"), LiveConsulEvent.ConsulTurnEnded()]);

        var result = await Handle(interview, silenceSeconds: 0);

        Assert.True(result.IsSuccess);
        Assert.Equal(FeedbackDiscussionEventKind.SilenceTimeout, _channel.Events[^1].Kind);
    }

    [Fact]
    public async Task Handle_RelaysTheConversationAndRecordsUsage()
    {
        var interview = FinishedInterview(_currentUser.UserId);
        AddReadyReport(interview);
        _consul.Script.AddRange(
        [
            LiveConsulEvent.ConsulAudio([1, 2]),
            LiveConsulEvent.ConsulText("What would you like to discuss?"),
            LiveConsulEvent.UsageReported(FakeLanguageModel.Usage),
            LiveConsulEvent.ConsulTurnEnded(),
            LiveConsulEvent.ApplicantText("Why was my answer about money flagged?"),
            LiveConsulEvent.Interrupted()
        ]);

        await Handle(interview);

        Assert.Equal([1, 2], Assert.Single(_channel.ConsulAudio));
        Assert.Equal(
        [
            FeedbackDiscussionEventKind.Ready,
            FeedbackDiscussionEventKind.ConsulText,
            FeedbackDiscussionEventKind.ConsulTurnEnded,
            FeedbackDiscussionEventKind.ApplicantText,
            FeedbackDiscussionEventKind.Interrupted
        ],
        [.. _channel.Events.Select(discussionEvent => discussionEvent.Kind)]);
        var usage = Assert.Single(_outbox.Events.OfType<AiUsageRecordedIntegrationEvent>());
        Assert.Equal("FeedbackDiscussion", usage.Purpose);
        Assert.Equal(2, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheApplicantHangsUp_Succeeds()
    {
        var interview = FinishedInterview(_currentUser.UserId);
        AddReadyReport(interview);
        _consul.KeepsOpen = true;
        _channel.ApplicantAudio.Add([7]);
        _channel.ApplicantLeaves = true;

        var result = await Handle(interview);

        Assert.True(result.IsSuccess);
        Assert.Equal([7], Assert.Single(_consul.ReceivedAudio));
    }

    [Fact]
    public async Task Handle_WhenTheConsulDisconnects_ReportsDiscussionEnded()
    {
        var interview = FinishedInterview(_currentUser.UserId);
        AddReadyReport(interview);

        var result = await Handle(interview);

        Assert.Equal(FeedbackReportErrors.DiscussionEnded, result.Error);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserOwnsIt_ReportsNotFound()
    {
        var interview = FinishedInterview(Guid.NewGuid());
        AddReadyReport(interview);

        var result = await Handle(interview);

        Assert.Equal(InterviewErrors.NotFound, result.Error);
        Assert.Null(_consul.Setup);
    }

    [Fact]
    public async Task Handle_WhenTheFeedbackIsStillBeingWritten_ReportsNotReady()
    {
        var interview = FinishedInterview(_currentUser.UserId);
        _feedbackReports.Insert(FeedbackReport.Request(interview, _clock.UtcNow));

        var result = await Handle(interview);

        Assert.Equal(FeedbackReportErrors.NotReady, result.Error);
        Assert.Null(_consul.Setup);
    }

    [Fact]
    public async Task Handle_WhenThereIsNoFeedback_ReportsNotFound()
    {
        var interview = FinishedInterview(_currentUser.UserId);

        var result = await Handle(interview);

        Assert.Equal(FeedbackReportErrors.NotFound, result.Error);
    }

    [Fact]
    public async Task Handle_WhenConsentIsWithdrawn_ReportsConsentMissing()
    {
        _users.AddProfile(_currentUser.UserId, hasConsent: false);
        var interview = FinishedInterview(_currentUser.UserId);
        AddReadyReport(interview);

        var result = await Handle(interview);

        Assert.Equal(InterviewErrors.ConsentMissing, result.Error);
        Assert.Null(_consul.Setup);
    }

    [Fact]
    public async Task Handle_WhenNoDiscussionPromptIsActive_ReportsDiscussionUnavailable()
    {
        _catalog.HasFeedbackDiscussionPrompt = false;
        var interview = FinishedInterview(_currentUser.UserId);
        AddReadyReport(interview);

        var result = await Handle(interview);

        Assert.Equal(FeedbackReportErrors.DiscussionUnavailable, result.Error);
    }

    [Fact]
    public async Task Handle_WhenSpeechIsUnavailable_ReportsSpeechUnavailable()
    {
        _consul.IsAvailable = false;
        var interview = FinishedInterview(_currentUser.UserId);
        AddReadyReport(interview);

        var result = await Handle(interview);

        Assert.Equal(InterviewErrors.SpeechUnavailable, result.Error);
        Assert.Empty(_channel.Events);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private Interview FinishedInterview(Guid userId)
    {
        var interview = _interviews.AddInProgress(userId);
        interview.SubmitAnswer(Answer, _clock.UtcNow);
        interview.Finish(_clock.UtcNow);
        return interview;
    }

    private FeedbackReport AddReadyReport(Interview interview)
    {
        var report = FeedbackReport.Request(interview, _clock.UtcNow);
        report.Complete(
            TestData.FeedbackPromptVersionId,
            64,
            RiskLevel.Medium,
            "Clear, but vague about money.",
            [FeedbackCriterion.Create(FeedbackCriterionKind.Clarity, 70, "Mostly clear.")],
            [AnswerReview.Create(1, "Too vague about the sponsor.", "My father, an engineer, pays from his salary.", true)],
            _clock.UtcNow);
        _feedbackReports.Insert(report);
        return report;
    }

    private Task<Result> Handle(Interview interview, int silenceSeconds = 10) =>
        new DiscussMyFeedbackCommandHandler(
            _unitOfWork,
            _interviews,
            _feedbackReports,
            _currentUser,
            _billing,
            new FeedbackDiscussionSetupBuilder(_catalog, _users, _documents),
            _consul,
            _outbox,
            _clock,
            Microsoft.Extensions.Options.Options.Create(new InterviewOptions { FeedbackDiscussionSilenceSeconds = silenceSeconds }))
            .Handle(new DiscussMyFeedbackCommand(interview.Id, _channel), default);
}
