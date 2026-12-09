namespace Visanion.Modules.Interviews.Infrastructure.Interviews;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Infrastructure.Database;

internal sealed class InterviewRepository(InterviewsDbContext dbContext) : IInterviewRepository
{
    public async Task<Interview?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Interviews
            .Include(x => x.Turns)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> HasInProgressAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.Interviews.AnyAsync(
            x => x.UserId == userId && x.Status == InterviewStatus.InProgress,
            cancellationToken);

    public async Task<Interview?> GetLatestFinishedAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.Interviews
            .Where(x => x.UserId == userId && x.Status == InterviewStatus.Finished)
            .OrderByDescending(x => x.FinishedOnUtc)
            .FirstOrDefaultAsync(cancellationToken);

    public void Insert(Interview interview) => dbContext.Interviews.Add(interview);

    public async Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        dbContext.Interviews.RemoveRange(
            await dbContext.Interviews.Include(x => x.Turns).Where(x => x.UserId == userId).ToListAsync(cancellationToken));
}
