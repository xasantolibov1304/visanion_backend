namespace Visanion.Modules.Audit.Presentation.IntegrationEvents;

using MediatR;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;
using Visanion.Modules.Audit.Application.AuditEntries.RecordAuditEntry;
using Visanion.Modules.Users.IntegrationEvents;

internal sealed class UsersPrivateDataViewedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<PrivateDataViewedIntegrationEvent>
{
    private const string SourceModule = "Users";

    public override async Task<Result> HandleAsync(
        PrivateDataViewedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default) =>
        await sender.Send(
            new RecordAuditEntryCommand(
                integrationEvent.Id,
                integrationEvent.AdminId,
                integrationEvent.UserId,
                SourceModule,
                integrationEvent.Resource,
                integrationEvent.ResourceId,
                integrationEvent.OccurredOnUtc),
            cancellationToken);
}
