namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Common.Domain;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Application.Interviews.SpeakQuestion;
using Visanion.Modules.Interviews.Application.Interviews.TranscribeAnswer;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.IntegrationEvents;

public class VoiceCommandHandlerTests
{
    private static readonly byte[] Audio = [1, 2, 3, 4];

    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeUsersService _users = new();
    private readonly FakeSpeechToText _speechToText = new();
    private readonly FakeTextToSpeech _textToSpeech = new();
    private readonly FakeClock _clock = new();
    private readonly FakeEventOutbox _outbox;

    public VoiceCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
        _users.AddProfile(_currentUser.UserId);
    }

    [Fact]
    public async Task Transcribe_ReturnsTheTrimmedTextAndRecordsUsage()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);

        var result = await Transcribe(interview.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal("I want to study data science.", result.Data.Text);
        Assert.Equal(interview.CurrentTurn.Id, result.Data.TurnId);
        Assert.Null(interview.CurrentTurn.Answer);
        Assert.Single(_outbox.Events.OfType<AiUsageRecordedIntegrationEvent>());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Transcribe_WhenNothingWasSaid_ReportsSpeechNotRecognized()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);
        _speechToText.Result = new Transcript("   ", FakeLanguageModel.Usage);

        var result = await Transcribe(interview.Id);

        Assert.Equal(InterviewErrors.SpeechNotRecognized, result.Error);
    }

    [Fact]
    public async Task Transcribe_WhenTheQuestionWasNotAskedYet_ReportsQuestionPending()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, firstQuestionAsked: false);

        var result = await Transcribe(interview.Id);

        Assert.Equal(InterviewErrors.QuestionPending, result.Error);
        Assert.Equal(0, _speechToText.CallCount);
    }

    [Fact]
    public async Task Transcribe_WhenAiConsentIsMissing_SendsNoAudio()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);
        _users.AddProfile(_currentUser.UserId, hasConsent: false);

        var result = await Transcribe(interview.Id);

        Assert.Equal(InterviewErrors.ConsentMissing, result.Error);
        Assert.Equal(0, _speechToText.CallCount);
    }

    [Fact]
    public async Task Transcribe_WhenAnotherUserOwnsIt_ReportsNotFound()
    {
        var interview = _interviews.AddInProgress(Guid.NewGuid());

        var result = await Transcribe(interview.Id);

        Assert.Equal(InterviewErrors.NotFound, result.Error);
        Assert.Equal(0, _speechToText.CallCount);
    }

    [Theory]
    [InlineData("audio/webm;codecs=opus", true)]
    [InlineData("audio/mp4", true)]
    [InlineData("video/mp4", false)]
    [InlineData("", false)]
    public void TranscribeValidator_ChecksTheAudioFormat(string contentType, bool isValid) =>
        Assert.Equal(
            isValid,
            new TranscribeAnswerCommandValidator().Validate(new TranscribeAnswerCommand(Guid.NewGuid(), Audio, contentType)).IsValid);

    [Fact]
    public void TranscribeValidator_RejectsTooLargeAudio()
    {
        var result = new TranscribeAnswerCommandValidator().Validate(
            new TranscribeAnswerCommand(Guid.NewGuid(), new byte[InterviewLimits.AudioMaxBytes + 1], "audio/webm"));

        Assert.Equal(InterviewErrors.AudioTooLarge.Code, Assert.Single(result.Errors).ErrorCode);
    }

    [Fact]
    public async Task Speak_ReadsTheQuestionAloud()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);

        var result = await Speak(interview.Id, interview.CurrentTurn.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal(interview.CurrentTurn.Question, _textToSpeech.SpokenText);
        Assert.Equal("audio/wav", result.Data.ContentType);
        Assert.Single(_outbox.Events.OfType<AiUsageRecordedIntegrationEvent>());
    }

    [Fact]
    public async Task Speak_WhenTheQuestionWasNotAskedYet_ReportsQuestionNotAsked()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, firstQuestionAsked: false);

        var result = await Speak(interview.Id, interview.CurrentTurn.Id);

        Assert.Equal(InterviewErrors.QuestionNotAsked, result.Error);
        Assert.Null(_textToSpeech.SpokenText);
    }

    [Fact]
    public async Task Speak_WhenAnotherUserOwnsIt_ReportsNotFound()
    {
        var interview = _interviews.AddInProgress(Guid.NewGuid());

        var result = await Speak(interview.Id, interview.CurrentTurn.Id);

        Assert.Equal(InterviewErrors.NotFound, result.Error);
    }

    private Task<Result<TranscriptResponse>> Transcribe(Guid interviewId) =>
        new TranscribeAnswerCommandHandler(_unitOfWork, _interviews, _currentUser, _users, _speechToText, _outbox, _clock)
            .Handle(new TranscribeAnswerCommand(interviewId, Audio, "audio/webm"), default);

    private Task<Result<SpeechResponse>> Speak(Guid interviewId, Guid turnId) =>
        new SpeakQuestionCommandHandler(_unitOfWork, _interviews, _currentUser, _textToSpeech, _outbox, _clock)
            .Handle(new SpeakQuestionCommand(interviewId, turnId), default);
}
