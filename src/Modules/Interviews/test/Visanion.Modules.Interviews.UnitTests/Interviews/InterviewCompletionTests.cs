namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.Interviews.FinishInterview;
using Visanion.Modules.Interviews.Application.Interviews.SubmitAnswer;
using Visanion.Modules.Interviews.Domain.FeedbackReports;

public class InterviewCompletionTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeFeedbackReportRepository _feedbackReports = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();
    private readonly FakeEventOutbox _outbox;

    public InterviewCompletionTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
    }

    [Fact]
    public async Task AnsweringTheLastQuestion_RequestsFeedbackInTheFeedbackLanguage()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId, maxTurns: 1);

        await new SubmitAnswerCommandHandler(_unitOfWork, _interviews, _feedbackReports, _currentUser, _outbox, _clock)
            .Handle(new SubmitAnswerCommand(interview.Id, "My father pays."), default);

        var report = Assert.Single(_feedbackReports.Reports);
        Assert.Equal(interview.Id, report.InterviewId);
        Assert.Equal(FeedbackStatus.Pending, report.Status);
        Assert.Equal("uz", report.Language);
    }

    [Fact]
    public async Task FinishingWithoutAnyAnswer_RequestsNoFeedback()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);

        var result = await new FinishInterviewCommandHandler(_unitOfWork, _interviews, _feedbackReports, _currentUser, _outbox, _clock)
            .Handle(new FinishInterviewCommand(interview.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(_feedbackReports.Reports);
    }
}
