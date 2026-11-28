namespace Visanion.Modules.Billing.Infrastructure.BillingAccounts;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Billing.Domain.BillingAccounts;
using Visanion.Modules.Billing.Infrastructure.Database;

internal sealed class BillingAccountRepository(BillingDbContext dbContext) : IBillingAccountRepository
{
    public async Task<BillingAccount?> GetAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.Accounts
            .Include(x => x.Entitlements)
            .SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public void Insert(BillingAccount account) => dbContext.Accounts.Add(account);

    public async Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        dbContext.Accounts.RemoveRange(
            await dbContext.Accounts.Include(x => x.Entitlements).Where(x => x.UserId == userId).ToListAsync(cancellationToken));
}
