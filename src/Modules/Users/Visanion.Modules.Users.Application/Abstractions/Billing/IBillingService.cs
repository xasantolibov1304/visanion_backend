namespace Visanion.Modules.Users.Application.Abstractions.Billing;

public interface IBillingService
{
    Task<IReadOnlyCollection<Guid>> GetSubscriberIdsAsync(CancellationToken cancellationToken = default);
}
