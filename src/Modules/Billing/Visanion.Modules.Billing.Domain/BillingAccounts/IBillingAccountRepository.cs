namespace Visanion.Modules.Billing.Domain.BillingAccounts;

public interface IBillingAccountRepository
{
    Task<BillingAccount?> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    void Insert(BillingAccount account);

    Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
