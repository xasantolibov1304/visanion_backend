namespace Visanion.Modules.Interviews.Infrastructure.Events;

using Visanion.Common.Application.EventBus;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Infrastructure.Database;

internal sealed class EventOutbox(InterviewsDbContext dbContext) : IEventOutbox
{
    public void Add(IIntegrationEvent integrationEvent) =>
        dbContext.Set<OutboxMessage>().Add(OutboxMessage.Create(integrationEvent));
}
