namespace Visanion.Modules.Interviews.Domain.FeedbackReports;

public interface IFeedbackReportRepository
{
    Task<FeedbackReport?> GetPendingByInterviewIdAsync(Guid interviewId, CancellationToken cancellationToken = default);

    Task<FeedbackReport?> GetLatestByInterviewIdAsync(Guid interviewId, CancellationToken cancellationToken = default);

    void Insert(FeedbackReport report);
}
