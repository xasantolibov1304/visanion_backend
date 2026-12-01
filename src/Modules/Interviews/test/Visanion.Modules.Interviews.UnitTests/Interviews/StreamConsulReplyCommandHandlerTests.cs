namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Common.Application.Ai;
using Visanion.Modules.Interviews.Application.Abstractions.Documents;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Application.Interviews.StreamConsulReply;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.IntegrationEvents;

public class StreamConsulReplyCommandHandlerTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeFeedbackReportRepository _feedbackReports = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeUsersService _users = new();
    private readonly FakeCatalogService _catalog = new();
    private readonly FakeDocumentsService _documents = new();
    private readonly FakeLanguageModel _model = new();
    private readonly FakeClock _clock = new();
    private readonly FakeEventOutbox _outbox;

    public StreamConsulReplyCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
        _users.AddProfile(_currentUser.UserId);
    }

    [Fact]
    public async Task Handle_StreamsTheQuestionAndSavesItWithItsUsage()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, firstQuestionAsked: false);
        var turn = interview.CurrentTurn;

        var events = await Stream(interview.Id, turn.Id);

        Assert.Equal(["Who will ", "pay for your studies?"], events.Where(e => e.Kind == ConsulReplyEventKind.Delta).Select(e => e.Text));
        Assert.Equal(ConsulReplyEventKind.Completed, events[^1].Kind);
        Assert.Equal("Who will pay for your studies?", turn.Question);
        Assert.Equal(_clock.UtcNow, turn.AskedOnUtc);
        var usage = Assert.Single(_outbox.Events.OfType<AiUsageRecordedIntegrationEvent>());
        Assert.Equal(FakeLanguageModel.Usage.InputTokens, usage.InputTokens);
        Assert.Equal(_currentUser.UserId, usage.UserId);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_SendsPreviousTurnsAsMessagesAfterTheStartMarker()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);
        interview.SubmitAnswer("To study.", _clock.UtcNow);

        await Stream(interview.Id, interview.CurrentTurn.Id);

        var request = Assert.Single(_model.Requests);
        Assert.Equal(ModelTier.Fast, request.Tier);
        Assert.Equal(300, request.MaxOutputTokens);
        Assert.Equal(
            [ModelRole.User, ModelRole.Assistant, ModelRole.User],
            request.Messages.Select(message => message.Role));
        Assert.Equal(InterviewPromptRenderer.StartMarker, request.Messages[0].Text);
        Assert.Equal("<answer>To study.</answer>", request.Messages[2].Text);
        Assert.DoesNotContain("To study.", request.SystemPrompt);
    }

    [Fact]
    public async Task Handle_SendsTheDocumentFactsBeforeTheStartMarkerAndNotInTheSystemPrompt()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, firstQuestionAsked: false);
        _documents.Documents.Add(new ApplicantDocument("FinancialStatement", [new ApplicantDocumentFact("Balance", "25000")]));

        await Stream(interview.Id, interview.CurrentTurn.Id);

        var request = Assert.Single(_model.Requests);
        Assert.Equal(
            "<applicant_documents>\n<document kind=\"FinancialStatement\">\n<fact name=\"Balance\">25000</fact>\n</document>\n</applicant_documents>\n"
            + InterviewPromptRenderer.StartMarker,
            request.Messages[0].Text);
        Assert.DoesNotContain("25000", request.SystemPrompt);
    }

    [Fact]
    public async Task Handle_WhenTheConsulClosesAfterEnoughAnswers_FinishesTheInterviewWithItsClosingWords()
    {
        var interview = AnsweredInterview(minTurns: 1);
        var turn = interview.CurrentTurn;
        _model.Script =
        [
            ModelChunk.Text("Thank you. That is all.<interv"),
            ModelChunk.Text("iew_complete />"),
            ModelChunk.Completed(FakeLanguageModel.Usage)
        ];

        var events = await Stream(interview.Id, turn.Id);

        Assert.Equal("Thank you. That is all.", string.Concat(events.Where(e => e.Kind == ConsulReplyEventKind.Delta).Select(e => e.Text)));
        Assert.Equal(ConsulReplyEventKind.Finished, events[^1].Kind);
        Assert.Equal("Thank you. That is all.", events[^1].Text);
        Assert.Equal(InterviewStatus.Finished, interview.Status);
        Assert.Equal("Thank you. That is all.", turn.Question);
        Assert.Single(_feedbackReports.Reports);
        Assert.Single(_outbox.Events.OfType<InterviewFinishedIntegrationEvent>());
        Assert.Single(_outbox.Events.OfType<AiUsageRecordedIntegrationEvent>());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheConsulClosesTooEarly_KeepsTheInterviewGoingWithoutTheMarker()
    {
        var interview = AnsweredInterview(minTurns: 3);
        var turn = interview.CurrentTurn;
        _model.Script = [ModelChunk.Text("Where will you live?<interview_complete />"), ModelChunk.Completed(FakeLanguageModel.Usage)];

        var events = await Stream(interview.Id, turn.Id);

        Assert.Equal(ConsulReplyEventKind.Completed, events[^1].Kind);
        Assert.True(interview.IsInProgress);
        Assert.Equal("Where will you live?", turn.Question);
        Assert.Empty(_feedbackReports.Reports);
    }

    [Fact]
    public async Task Handle_WhenTheApplicantIsAbusive_EndsTheInterviewAtOnceEvenBeforeTheMinimum()
    {
        var interview = AnsweredInterview(minTurns: 3);
        var turn = interview.CurrentTurn;
        _model.Script =
        [
            ModelChunk.Text("<interview_terminated reason=\"misconduct\" />This interview is over."),
            ModelChunk.Completed(FakeLanguageModel.Usage)
        ];

        var events = await Stream(interview.Id, turn.Id);

        Assert.Equal("This interview is over.", string.Concat(events.Where(e => e.Kind == ConsulReplyEventKind.Delta).Select(e => e.Text)));
        Assert.Equal(ConsulReplyEventKind.Finished, events[^1].Kind);
        Assert.Equal(ConductViolation.Misconduct, events[^1].TerminatedFor);
        Assert.Equal(ConductViolation.Misconduct, interview.TerminatedFor);
        Assert.Equal(InterviewStatus.Finished, interview.Status);
        Assert.Single(_feedbackReports.Reports);
        Assert.Single(_outbox.Events.OfType<InterviewFinishedIntegrationEvent>());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenAnAnswerIsOffTopic_SavesTheWarningAsTheNextQuestion()
    {
        var interview = AnsweredInterview(minTurns: 1);
        var turn = interview.CurrentTurn;
        _model.Script =
        [
            ModelChunk.Text("<warning reason=\"off_topic\" />Please answer my question. Why this university?"),
            ModelChunk.Completed(FakeLanguageModel.Usage)
        ];

        var events = await Stream(interview.Id, turn.Id);

        Assert.Equal(ConsulReplyEventKind.Completed, events[^1].Kind);
        Assert.Equal(ConductViolation.OffTopic, events[^1].Warning);
        Assert.True(interview.IsInProgress);
        Assert.Equal(ConductViolation.OffTopic, turn.Warning);
        Assert.Equal("Please answer my question. Why this university?", turn.Question);
    }

    [Fact]
    public async Task Handle_WhenTheConsulEndsForOffTopicTooSoon_GivesAWarningInstead()
    {
        var interview = AnsweredInterview(minTurns: 1);
        var turn = interview.CurrentTurn;
        _model.Script =
        [
            ModelChunk.Text("<interview_terminated reason=\"off_topic\" />Please keep to the interview."),
            ModelChunk.Completed(FakeLanguageModel.Usage)
        ];

        await Stream(interview.Id, turn.Id);

        Assert.True(interview.IsInProgress);
        Assert.Null(interview.TerminatedFor);
        Assert.Equal(ConductViolation.OffTopic, turn.Warning);
    }

    [Fact]
    public async Task Handle_WhenTheLanguageWarningIsUsedUp_EndsTheInterviewEvenIfTheConsulOnlyWarns()
    {
        var interview = AnsweredInterview(minTurns: 3);
        interview.AddressViolation(interview.CurrentTurn.Id, ConductViolation.WrongLanguage, "Please answer in English.", 1, _clock.UtcNow);
        interview.SubmitAnswer("Yana o'zbekcha.", _clock.UtcNow);
        var turn = interview.CurrentTurn;
        _model.Script =
        [
            ModelChunk.Text("<warning reason=\"wrong_language\" />English, please."),
            ModelChunk.Completed(FakeLanguageModel.Usage)
        ];

        var events = await Stream(interview.Id, turn.Id);

        Assert.Equal(ConsulReplyEventKind.Finished, events[^1].Kind);
        Assert.Equal(ConductViolation.WrongLanguage, events[^1].TerminatedFor);
        Assert.Equal(ConductViolation.WrongLanguage, interview.TerminatedFor);
        Assert.Null(turn.Warning);
    }

    [Fact]
    public async Task Handle_SendsEarlierWarningsBackToTheModelWithTheirMarker()
    {
        var interview = AnsweredInterview(minTurns: 1);
        interview.AddressViolation(interview.CurrentTurn.Id, ConductViolation.OffTopic, "Stay on topic. Who pays?", 2, _clock.UtcNow);
        interview.SubmitAnswer("My father.", _clock.UtcNow);

        await Stream(interview.Id, interview.CurrentTurn.Id);

        var request = Assert.Single(_model.Requests);
        Assert.Equal("<warning reason=\"off_topic\" />Stay on topic. Who pays?", request.Messages[3].Text);
    }

    [Fact]
    public async Task Handle_WhenTheClosingTurnIsRequestedAgain_ReplaysItAsFinished()
    {
        var interview = AnsweredInterview(minTurns: 1);
        interview.Conclude(interview.CurrentTurn.Id, "That is all.", _clock.UtcNow);

        var events = await Stream(interview.Id, interview.CurrentTurn.Id);

        Assert.Equal(ConsulReplyEventKind.Finished, events[^1].Kind);
        Assert.Empty(_model.Requests);
    }

    [Fact]
    public async Task Handle_WhenTheTurnAlreadyHasAQuestion_ReplaysItWithoutCallingTheModel()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);

        var events = await Stream(interview.Id, interview.CurrentTurn.Id);

        Assert.Equal(interview.CurrentTurn.Question, events[0].Text);
        Assert.Equal(ConsulReplyEventKind.Completed, events[^1].Kind);
        Assert.Empty(_model.Requests);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheModelFails_ReportsModelUnavailableAndSavesNothing()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, firstQuestionAsked: false);
        _model.Script = [ModelChunk.Text("Who"), ModelChunk.Failed(AiErrors.ProviderUnavailable)];

        var events = await Stream(interview.Id, interview.CurrentTurn.Id);

        Assert.Equal(InterviewErrors.ModelUnavailable.Code, events[^1].ErrorCode);
        Assert.False(interview.CurrentTurn.IsAsked);
        Assert.Empty(_outbox.Events);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenAiConsentIsWithdrawn_ReportsConsentMissingWithoutCallingTheModel()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, firstQuestionAsked: false);
        _users.AddProfile(_currentUser.UserId, hasConsent: false);

        var events = await Stream(interview.Id, interview.CurrentTurn.Id);

        Assert.Equal(InterviewErrors.ConsentMissing.Code, Assert.Single(events).ErrorCode);
        Assert.Empty(_model.Requests);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserOwnsIt_ReportsNotFound()
    {
        var interview = _interviews.AddInProgress(Guid.NewGuid(), firstQuestionAsked: false);

        var events = await Stream(interview.Id, interview.CurrentTurn.Id);

        Assert.Equal(InterviewErrors.NotFound.Code, Assert.Single(events).ErrorCode);
        Assert.Empty(_model.Requests);
    }

    [Fact]
    public async Task Handle_WhenTheInterviewIsFinished_ReportsAlreadyFinished()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, firstQuestionAsked: false);
        interview.Finish(_clock.UtcNow);

        var events = await Stream(interview.Id, interview.CurrentTurn.Id);

        Assert.Equal(InterviewErrors.AlreadyFinished.Code, Assert.Single(events).ErrorCode);
    }

    private Interview AnsweredInterview(int minTurns)
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, maxTurns: 5, minTurns: minTurns);
        interview.SubmitAnswer("To study.", _clock.UtcNow);
        return interview;
    }

    private Task<List<ConsulReplyEvent>> Stream(Guid interviewId, Guid turnId) =>
        TestData.ToListAsync(Handler().Handle(new StreamConsulReplyCommand(interviewId, turnId), default));

    private StreamConsulReplyCommandHandler Handler() =>
        new(
            _unitOfWork,
            _interviews,
            _feedbackReports,
            _currentUser,
            new ConsulRequestBuilder(_catalog, _users, _documents, TestData.Options()),
            _model,
            _outbox,
            _clock,
            TestData.Options());
}
