namespace Visanion.Modules.Billing.Domain.UsageLimits;

public interface IUsageLimitRepository
{
    Task<UsageLimit> GetCurrentAsync(CancellationToken cancellationToken = default);
}
