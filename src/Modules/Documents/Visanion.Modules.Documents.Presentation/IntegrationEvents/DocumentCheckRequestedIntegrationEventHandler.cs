namespace Visanion.Modules.Documents.Presentation.IntegrationEvents;

using MediatR;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.DocumentChecks.RunDocumentCheck;
using Visanion.Modules.Documents.IntegrationEvents;

internal sealed class DocumentCheckRequestedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<DocumentCheckRequestedIntegrationEvent>
{
    public override async Task<Result> HandleAsync(
        DocumentCheckRequestedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default) =>
        await sender.Send(new RunDocumentCheckCommand(integrationEvent.DocumentCheckId), cancellationToken);
}
