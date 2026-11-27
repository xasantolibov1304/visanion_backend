namespace Visanion.Modules.Interviews.UnitTests.FeedbackReports;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.FeedbackReports.RetryMyFeedback;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.IntegrationEvents;

public class RetryMyFeedbackCommandHandlerTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeFeedbackReportRepository _feedbackReports = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();
    private readonly FakeEventOutbox _outbox;

    public RetryMyFeedbackCommandHandlerTests()
    {
        _outbox = new FakeEventOutbox(_unitOfWork);
    }

    [Fact]
    public async Task Handle_PutsAFailedReportBackInTheQueue()
    {
        var report = AddReport(_currentUser.UserId);
        report.Fail(FeedbackReportErrors.ModelUnavailable.Code, _clock.UtcNow);

        var result = await Handler().Handle(new RetryMyFeedbackCommand(report.InterviewId), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(FeedbackStatus.Pending, report.Status);
        Assert.Null(report.FailureCode);
        Assert.Single(_outbox.Events.OfType<FeedbackRequestedIntegrationEvent>());
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheReportIsStillPending_ReportsNotFailed()
    {
        var report = AddReport(_currentUser.UserId);

        var result = await Handler().Handle(new RetryMyFeedbackCommand(report.InterviewId), default);

        Assert.Equal(FeedbackReportErrors.NotFailed, result.Error);
        Assert.Empty(_outbox.Events);
    }

    [Fact]
    public async Task Handle_WhenAnotherUserOwnsIt_ReportsNotFound()
    {
        var report = AddReport(Guid.NewGuid());
        report.Fail(FeedbackReportErrors.ModelUnavailable.Code, _clock.UtcNow);

        var result = await Handler().Handle(new RetryMyFeedbackCommand(report.InterviewId), default);

        Assert.Equal(FeedbackReportErrors.NotFound, result.Error);
        Assert.Equal(FeedbackStatus.Failed, report.Status);
    }

    private FeedbackReport AddReport(Guid userId)
    {
        var report = FeedbackReport.Request(_interviews.AddInProgress(userId), _clock.UtcNow);
        _feedbackReports.Insert(report);
        return report;
    }

    private RetryMyFeedbackCommandHandler Handler() => new(_unitOfWork, _feedbackReports, _currentUser, _outbox, _clock);
}
