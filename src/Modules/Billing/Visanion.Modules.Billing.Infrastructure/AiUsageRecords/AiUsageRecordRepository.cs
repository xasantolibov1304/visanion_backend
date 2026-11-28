namespace Visanion.Modules.Billing.Infrastructure.AiUsageRecords;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Billing.Domain.AiUsageRecords;
using Visanion.Modules.Billing.Infrastructure.Database;

internal sealed class AiUsageRecordRepository(BillingDbContext dbContext) : IAiUsageRecordRepository
{
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.AiUsageRecords.AnyAsync(x => x.Id == id, cancellationToken);

    public void Insert(AiUsageRecord record) => dbContext.AiUsageRecords.Add(record);

    public async Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        dbContext.AiUsageRecords.RemoveRange(
            await dbContext.AiUsageRecords.Where(x => x.UserId == userId).ToListAsync(cancellationToken));
}
