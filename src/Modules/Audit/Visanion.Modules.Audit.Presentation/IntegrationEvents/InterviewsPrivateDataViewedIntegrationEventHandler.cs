namespace Visanion.Modules.Audit.Presentation.IntegrationEvents;

using MediatR;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;
using Visanion.Modules.Audit.Application.AuditEntries.RecordAuditEntry;
using Visanion.Modules.Interviews.IntegrationEvents;

internal sealed class InterviewsPrivateDataViewedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<PrivateDataViewedIntegrationEvent>
{
    private const string SourceModule = "Interviews";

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
