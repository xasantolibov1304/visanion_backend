namespace Visanion.Modules.Billing.Infrastructure.UsageLimits;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Billing.Domain.UsageLimits;
using Visanion.Modules.Billing.Infrastructure.Database;

internal sealed class UsageLimitRepository(BillingDbContext dbContext) : IUsageLimitRepository
{
    public async Task<UsageLimit> GetCurrentAsync(CancellationToken cancellationToken = default) =>
        await dbContext.UsageLimits.SingleAsync(x => x.Id == UsageLimit.CurrentId, cancellationToken);
}
