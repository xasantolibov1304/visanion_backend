namespace Visanion.Modules.Interviews.Infrastructure.FeedbackReports;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Infrastructure.Database;

internal sealed class FeedbackReportRepository(InterviewsDbContext dbContext) : IFeedbackReportRepository
{
    public async Task<FeedbackReport?> GetPendingByInterviewIdAsync(
        Guid interviewId,
        CancellationToken cancellationToken = default) =>
        await dbContext.FeedbackReports
            .Include(x => x.Criteria)
            .Include(x => x.AnswerReviews)
            .SingleOrDefaultAsync(x => x.InterviewId == interviewId && x.Status == FeedbackStatus.Pending, cancellationToken);

    public async Task<FeedbackReport?> GetLatestByInterviewIdAsync(
        Guid interviewId,
        CancellationToken cancellationToken = default) =>
        await dbContext.FeedbackReports
            .Include(x => x.Criteria)
            .Include(x => x.AnswerReviews)
            .Where(x => x.InterviewId == interviewId)
            .OrderByDescending(x => x.RequestedOnUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public void Insert(FeedbackReport report) => dbContext.FeedbackReports.Add(report);
}
