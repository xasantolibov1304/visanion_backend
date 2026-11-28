namespace Visanion.Modules.Billing.Infrastructure.InterviewCharges;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Billing.Domain.InterviewCharges;
using Visanion.Modules.Billing.Infrastructure.Database;

internal sealed class InterviewChargeRepository(BillingDbContext dbContext) : IInterviewChargeRepository
{
    public async Task<bool> IsChargedAsync(Guid interviewId, CancellationToken cancellationToken = default) =>
        await dbContext.InterviewCharges.AnyAsync(x => x.InterviewId == interviewId, cancellationToken);

    public void Insert(InterviewCharge charge) => dbContext.InterviewCharges.Add(charge);

    public async Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        dbContext.InterviewCharges.RemoveRange(
            await dbContext.InterviewCharges.Where(x => x.UserId == userId).ToListAsync(cancellationToken));
}
