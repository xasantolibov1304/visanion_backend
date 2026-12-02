namespace Visanion.Modules.Billing.Infrastructure.Packages;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Billing.Domain.Packages;
using Visanion.Modules.Billing.Infrastructure.Database;

internal sealed class PackageRepository(BillingDbContext dbContext) : IPackageRepository
{
    public async Task<Package?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Packages
            .Include(x => x.Names)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> IsCodeTakenAsync(string code, CancellationToken cancellationToken = default) =>
        await dbContext.Packages.AnyAsync(x => x.Code == code, cancellationToken);

    public void Insert(Package package) => dbContext.Packages.Add(package);
}
