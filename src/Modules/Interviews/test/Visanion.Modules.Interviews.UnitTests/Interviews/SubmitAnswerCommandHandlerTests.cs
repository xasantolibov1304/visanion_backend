namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.Interviews.SubmitAnswer;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.IntegrationEvents;

public class SubmitAnswerCommandHandlerTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeFeedbackReportRepository _feedbackReports = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();
    private readonly FakeEventOutbox _outbox;

    public SubmitAnswerCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
    }

    [Fact]
    public async Task Handle_SavesTheAnswerAndOpensTheNextTurn()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);
        var firstTurn = interview.CurrentTurn;

        var result = await Handler().Handle(new SubmitAnswerCommand(interview.Id, "  To study computer science.  "), default);

        Assert.True(result.IsSuccess);
        Assert.Equal("To study computer science.", firstTurn.Answer);
        Assert.Equal(2, interview.Turns.Count);
        Assert.Equal(interview.CurrentTurn.Id, result.Data.NextTurnId);
        Assert.False(result.Data.IsFinished);
        Assert.Empty(_outbox.Events);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheLastTurnIsAnswered_FinishesTheInterview()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, maxTurns: 1);

        var result = await Handler().Handle(new SubmitAnswerCommand(interview.Id, "My father pays."), default);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data.IsFinished);
        Assert.Null(result.Data.NextTurnId);
        Assert.Equal(InterviewStatus.Finished, interview.Status);
        Assert.Single(_outbox.Events.OfType<InterviewFinishedIntegrationEvent>());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheQuestionWasNotAskedYet_ReportsQuestionPending()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, firstQuestionAsked: false);

        var result = await Handler().Handle(new SubmitAnswerCommand(interview.Id, "Hello"), default);

        Assert.Equal(InterviewErrors.QuestionPending, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheInterviewIsFinished_ReportsAlreadyFinished()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);
        interview.Finish(_clock.UtcNow);

        var result = await Handler().Handle(new SubmitAnswerCommand(interview.Id, "Hello"), default);

        Assert.Equal(InterviewErrors.AlreadyFinished, result.Error);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserOwnsIt_ReportsNotFound()
    {
        var interview = _interviews.AddInProgress(Guid.NewGuid());

        var result = await Handler().Handle(new SubmitAnswerCommand(interview.Id, "Hello"), default);

        Assert.Equal(InterviewErrors.NotFound, result.Error);
        Assert.Null(interview.CurrentTurn.Answer);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private SubmitAnswerCommandHandler Handler() => new(_unitOfWork, _interviews, _feedbackReports, _currentUser, _outbox, _clock);
}
