namespace Visanion.Modules.Billing.Presentation.IntegrationEvents;

using MediatR;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.BillingAccounts.DeleteBillingDataForUser;
using Visanion.Modules.Users.IntegrationEvents;

internal sealed class UserDeletedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<UserDeletedIntegrationEvent>
{
    public override async Task<Result> HandleAsync(
        UserDeletedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default) =>
        await sender.Send(new DeleteBillingDataForUserCommand(integrationEvent.UserId), cancellationToken);
}
