namespace Visanion.Modules.Users.Billing;

using MediatR;
using Visanion.Modules.Billing.Application.BillingAccounts.GetSubscriberIds;
using Visanion.Modules.Users.Application.Abstractions.Billing;

public sealed class BillingService(ISender sender) : IBillingService
{
    public async Task<IReadOnlyCollection<Guid>> GetSubscriberIdsAsync(CancellationToken cancellationToken = default)
    {
        var subscriberIds = await sender.Send(new GetSubscriberIdsQuery(), cancellationToken);

        return subscriberIds.Data;
    }
}
