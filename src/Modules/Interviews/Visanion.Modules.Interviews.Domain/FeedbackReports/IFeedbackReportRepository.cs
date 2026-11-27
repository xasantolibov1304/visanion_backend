namespace Visanion.Modules.Interviews.Domain.FeedbackReports;

public interface IFeedbackReportRepository
{
    Task<FeedbackReport?> GetByInterviewIdAsync(Guid interviewId, CancellationToken cancellationToken = default);

    void Insert(FeedbackReport report);
}
