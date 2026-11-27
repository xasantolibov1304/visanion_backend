namespace Visanion.Modules.Interviews.UnitTests.FeedbackReports;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.FeedbackReports.RegenerateFeedback;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.IntegrationEvents;

public class RegenerateFeedbackCommandHandlerTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeFeedbackReportRepository _feedbackReports = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _admin = new();
    private readonly FakeClock _clock = new();
    private readonly FakeEventOutbox _outbox;
    private readonly Interview _interview;

    public RegenerateFeedbackCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
        _interview = _interviews.AddInProgress(Guid.NewGuid());
        _interview.SubmitAnswer("To study.", _clock.UtcNow);
        _interview.Finish(_clock.UtcNow);
    }

    [Fact]
    public async Task Handle_KeepsTheOldReportAndQueuesANewOne()
    {
        var old = AddReport(FeedbackStatus.Ready);

        var result = await Handle();

        Assert.True(result.IsSuccess);
        Assert.Equal(2, _feedbackReports.Reports.Count);
        Assert.Equal(FeedbackStatus.Ready, old.Status);
        var report = _feedbackReports.Reports.Single(report => report.Id == result.Data);
        Assert.Equal(FeedbackStatus.Pending, report.Status);
        Assert.Equal(_admin.UserId, report.RequestedByUserId);
        Assert.Equal(_interview.UserId, report.UserId);
        Assert.Single(_outbox.Events.OfType<FeedbackRequestedIntegrationEvent>());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenAReportIsBeingWritten_ReportsAlreadyPending()
    {
        AddReport(FeedbackStatus.Pending);

        var result = await Handle();

        Assert.Equal(FeedbackReportErrors.AlreadyPending, result.Error);
        Assert.Single(_feedbackReports.Reports);
    }

    [Fact]
    public async Task Handle_WhenTheInterviewIsInProgress_ReportsInterviewNotFinished()
    {
        var running = _interviews.AddInProgress(Guid.NewGuid());

        var result = await Handler().Handle(new RegenerateFeedbackCommand(running.Id), default);

        Assert.Equal(FeedbackReportErrors.InterviewNotFinished, result.Error);
    }

    [Fact]
    public async Task Handle_WhenNothingWasAnswered_ReportsNoAnswers()
    {
        var empty = _interviews.AddInProgress(Guid.NewGuid());
        empty.Finish(_clock.UtcNow);

        var result = await Handler().Handle(new RegenerateFeedbackCommand(empty.Id), default);

        Assert.Equal(FeedbackReportErrors.NoAnswers, result.Error);
        Assert.Empty(_outbox.Events);
    }

    [Fact]
    public async Task Handle_WhenTheInterviewIsMissing_ReportsNotFound()
    {
        var result = await Handler().Handle(new RegenerateFeedbackCommand(Guid.NewGuid()), default);

        Assert.Equal(InterviewErrors.NotFound, result.Error);
    }

    private FeedbackReport AddReport(FeedbackStatus status)
    {
        var report = FeedbackReport.Request(_interview, _clock.UtcNow);
        if (status != FeedbackStatus.Pending)
        {
            report.Fail("Test", _clock.UtcNow);
            report.Status = status;
        }

        _feedbackReports.Insert(report);
        return report;
    }

    private Task<Visanion.Common.Domain.Result<Guid>> Handle() =>
        Handler().Handle(new RegenerateFeedbackCommand(_interview.Id), default);

    private RegenerateFeedbackCommandHandler Handler() =>
        new(_unitOfWork, _interviews, _feedbackReports, _admin, _outbox, _clock);
}
