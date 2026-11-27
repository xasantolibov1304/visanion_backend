namespace Visanion.Modules.Documents.Presentation.IntegrationEvents;

using MediatR;
using Visanion.Common.Application.EventBus;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Documents.AnalyzeDocument;
using Visanion.Modules.Documents.IntegrationEvents;

internal sealed class DocumentUploadedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<DocumentUploadedIntegrationEvent>
{
    public override async Task<Result> HandleAsync(
        DocumentUploadedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default) =>
        await sender.Send(new AnalyzeDocumentCommand(integrationEvent.DocumentId), cancellationToken);
}
