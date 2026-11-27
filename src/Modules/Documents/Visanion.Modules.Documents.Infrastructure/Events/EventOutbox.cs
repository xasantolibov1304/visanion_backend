namespace Visanion.Modules.Documents.Infrastructure.Events;

using Visanion.Common.Application.EventBus;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Modules.Documents.Application.Abstractions.Events;
using Visanion.Modules.Documents.Infrastructure.Database;

internal sealed class EventOutbox(DocumentsDbContext dbContext) : IEventOutbox
{
    public void Add(IIntegrationEvent integrationEvent) =>
        dbContext.Set<OutboxMessage>().Add(OutboxMessage.Create(integrationEvent));
}
