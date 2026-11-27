namespace Visanion.Modules.Interviews.UnitTests.Interviews.Live;

using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Application.Interviews.RunLiveInterview;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.IntegrationEvents;

public class RunLiveInterviewCommandHandlerTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeFeedbackReportRepository _feedbackReports = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeUsersService _users = new();
    private readonly FakeCatalogService _catalog = new();
    private readonly FakeDocumentsService _documents = new();
    private readonly FakeLiveConsul _consul = new();
    private readonly FakeLiveInterviewChannel _channel = new();
    private readonly FakeEventOutbox _outbox = new(new FakeUnitOfWork());
    private readonly FakeClock _clock = new();

    public RunLiveInterviewCommandHandlerTests()
    {
        _users.AddProfile(_currentUser.UserId);
    }

    [Fact]
    public async Task Handle_SavesTheConsulsFirstQuestionFromItsSpeech()
    {
        var interview = VoiceInterview(maxTurns: 3, firstQuestionAsked: false);
        _consul.Script.AddRange(
        [
            LiveConsulEvent.ConsulAudio([1, 2]),
            LiveConsulEvent.ConsulText("Good morning. Why "),
            LiveConsulEvent.ConsulText("this university?"),
            LiveConsulEvent.ConsulTurnEnded()
        ]);

        await Handle(interview);

        Assert.Equal("Good morning. Why this university?", interview.CurrentTurn.Question);
        Assert.True(_consul.Setup!.ConsulSpeaksFirst);
        Assert.Equal(InterviewPromptRenderer.StartMarker, Assert.Single(_consul.Setup.History).Text);
        Assert.Equal([1, 2], Assert.Single(_channel.ConsulAudio));
        Assert.Equal(LiveInterviewEventKind.Ready, _channel.Events[0].Kind);
        var saved = Assert.Single(_channel.Events, liveEvent => liveEvent.Kind == LiveInterviewEventKind.QuestionSaved);
        Assert.Equal(interview.CurrentTurn.Id, saved.TurnId);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_SavesTheSpokenAnswerAndTheNextQuestion()
    {
        var interview = VoiceInterview(maxTurns: 3);
        var firstTurn = interview.CurrentTurn;
        _consul.Script.AddRange(
        [
            LiveConsulEvent.ApplicantText("To study "),
            LiveConsulEvent.ApplicantText("data science."),
            LiveConsulEvent.ConsulText("Who pays for it?"),
            LiveConsulEvent.ConsulTurnEnded()
        ]);

        await Handle(interview);

        Assert.False(_consul.Setup!.ConsulSpeaksFirst);
        Assert.Equal(ModelRole.Assistant, _consul.Setup.History[^1].Role);
        Assert.Equal("To study data science.", firstTurn.Answer);
        Assert.Equal("Who pays for it?", interview.CurrentTurn.Question);
        Assert.Equal(2, interview.CurrentTurn.Number);
        var answer = Assert.Single(_channel.Events, liveEvent => liveEvent.Kind == LiveInterviewEventKind.AnswerSaved);
        Assert.Equal(firstTurn.Id, answer.TurnId);
        Assert.Equal(interview.CurrentTurn.Id, answer.NextTurnId);
        Assert.Contains(_channel.Events, liveEvent => liveEvent.Kind == LiveInterviewEventKind.ApplicantText);
    }

    [Fact]
    public async Task Handle_WhenTheConsulSpeaksWithoutAnAnswer_KeepsWaitingForTheAnswer()
    {
        var interview = VoiceInterview(maxTurns: 3);
        var question = interview.CurrentTurn.Question;
        _consul.Script.AddRange([LiveConsulEvent.ConsulText("Please answer the question."), LiveConsulEvent.ConsulTurnEnded()]);

        await Handle(interview);

        Assert.Equal(question, interview.CurrentTurn.Question);
        Assert.False(interview.CurrentTurn.IsAnswered);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_AfterTheLastAnswer_FinishesWithoutPlayingAnotherQuestion()
    {
        var interview = VoiceInterview(maxTurns: 1);
        _consul.Script.AddRange(
        [
            LiveConsulEvent.ApplicantText("My father pays."),
            LiveConsulEvent.ConsulAudio([9]),
            LiveConsulEvent.ConsulText("What does he do?"),
            LiveConsulEvent.ConsulTurnEnded(),
            LiveConsulEvent.ConsulText("never reached"),
        ]);

        var result = await Handle(interview);

        Assert.True(result.IsSuccess);
        Assert.Equal(InterviewStatus.Finished, interview.Status);
        Assert.Equal("My father pays.", interview.Turns.Single().Answer);
        Assert.Empty(_channel.ConsulAudio);
        Assert.DoesNotContain(_channel.Events, liveEvent => liveEvent.Kind == LiveInterviewEventKind.ConsulText);
        Assert.Equal(LiveInterviewEventKind.Finished, _channel.Events[^1].Kind);
        Assert.Single(_feedbackReports.Reports);
        Assert.Single(_outbox.Events.OfType<InterviewFinishedIntegrationEvent>());
    }

    [Fact]
    public async Task Handle_RecordsTheReportedUsage()
    {
        var interview = VoiceInterview(maxTurns: 3);
        _consul.Script.Add(LiveConsulEvent.UsageReported(new ModelUsage("gemini-live", 500, 80, 0, 0)));

        await Handle(interview);

        var usage = Assert.Single(_outbox.Events.OfType<AiUsageRecordedIntegrationEvent>());
        Assert.Equal("LiveConsul", usage.Purpose);
        Assert.Equal(500, usage.InputTokens);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_ForwardsTheApplicantsAudioToTheConsul()
    {
        var interview = VoiceInterview(maxTurns: 3);
        _channel.ApplicantAudio.Add([7, 7]);
        _channel.ApplicantLeaves = true;
        _consul.Script.Clear();

        var result = await Handle(interview, keepConsulOpen: true);

        Assert.True(result.IsSuccess);
        Assert.Equal([7, 7], Assert.Single(_consul.ReceivedAudio));
    }

    [Fact]
    public async Task Handle_WhenTheConsulConnectionEnds_ReportsSessionEnded()
    {
        var interview = VoiceInterview(maxTurns: 3);

        var result = await Handle(interview);

        Assert.Equal(InterviewErrors.LiveSessionEnded, result.Error);
    }

    [Fact]
    public async Task Handle_ForATextInterview_ReportsNotVoiceInterview()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);

        var result = await Handle(interview);

        Assert.Equal(InterviewErrors.NotVoiceInterview, result.Error);
        Assert.Null(_consul.Setup);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserOwnsIt_ReportsNotFound()
    {
        var interview = _interviews.AddInProgress(Guid.NewGuid());
        interview.Mode = InterviewMode.Voice;

        var result = await Handle(interview);

        Assert.Equal(InterviewErrors.NotFound, result.Error);
        Assert.Null(_consul.Setup);
    }

    [Fact]
    public async Task Handle_WhenLiveVoiceIsNotConfigured_ReportsSpeechUnavailable()
    {
        var interview = VoiceInterview(maxTurns: 3);
        _consul.IsAvailable = false;

        var result = await Handle(interview);

        Assert.Equal(InterviewErrors.SpeechUnavailable, result.Error);
    }

    private Interview VoiceInterview(int maxTurns, bool firstQuestionAsked = true)
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, maxTurns, firstQuestionAsked);
        interview.Mode = InterviewMode.Voice;
        return interview;
    }

    private async Task<Result> Handle(Interview interview, bool keepConsulOpen = false)
    {
        var consul = keepConsulOpen ? new OpenConsul(_consul) : (ILiveConsul)_consul;

        return await new RunLiveInterviewCommandHandler(
            _unitOfWork,
            _interviews,
            _feedbackReports,
            _currentUser,
            new ConsulRequestBuilder(_catalog, _users, _documents, TestData.Options()),
            consul,
            _outbox,
            _clock,
            TestData.Options()).Handle(new RunLiveInterviewCommand(interview.Id, _channel), default);
    }

    private sealed class OpenConsul(FakeLiveConsul inner) : ILiveConsul, ILiveConsulSession
    {
        public async Task<Result<ILiveConsulSession>> ConnectAsync(LiveConsulSetup setup, CancellationToken cancellationToken = default)
        {
            await inner.ConnectAsync(setup, cancellationToken);
            return Result.Success<ILiveConsulSession>(this);
        }

        public Task SendAudioAsync(ReadOnlyMemory<byte> pcm, CancellationToken cancellationToken = default)
        {
            inner.ReceivedAudio.Add(pcm.ToArray());
            return Task.CompletedTask;
        }

        public async IAsyncEnumerable<LiveConsulEvent> ReadEventsAsync(
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            yield break;
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
