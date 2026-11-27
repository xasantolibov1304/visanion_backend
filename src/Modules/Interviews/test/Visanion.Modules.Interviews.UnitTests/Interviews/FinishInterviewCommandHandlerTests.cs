namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.Interviews.FinishInterview;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.IntegrationEvents;

public class FinishInterviewCommandHandlerTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeFeedbackReportRepository _feedbackReports = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();
    private readonly FakeEventOutbox _outbox;

    public FinishInterviewCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
    }

    [Fact]
    public async Task Handle_FinishesTheInterview()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);

        var result = await Handler().Handle(new FinishInterviewCommand(interview.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(InterviewStatus.Finished, interview.Status);
        Assert.Equal(_clock.UtcNow, interview.FinishedOnUtc);
        var finished = Assert.Single(_outbox.Events.OfType<InterviewFinishedIntegrationEvent>());
        Assert.Equal("Ai", finished.Interviewer);
        Assert.Equal(0, finished.AnsweredTurns);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenItIsAlreadyFinished_ReportsAlreadyFinished()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);
        interview.Finish(_clock.UtcNow);

        var result = await Handler().Handle(new FinishInterviewCommand(interview.Id), default);

        Assert.Equal(InterviewErrors.AlreadyFinished, result.Error);
        Assert.Empty(_outbox.Events);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserOwnsIt_ReportsNotFound()
    {
        var interview = _interviews.AddInProgress(Guid.NewGuid());

        var result = await Handler().Handle(new FinishInterviewCommand(interview.Id), default);

        Assert.Equal(InterviewErrors.NotFound, result.Error);
        Assert.Equal(InterviewStatus.InProgress, interview.Status);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private FinishInterviewCommandHandler Handler() => new(_unitOfWork, _interviews, _feedbackReports, _currentUser, _outbox, _clock);
}
