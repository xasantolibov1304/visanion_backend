namespace Visanion.Modules.Users.Infrastructure.Events;

using Visanion.Common.Application.EventBus;
using Visanion.Common.Infrastructure.Outbox;
using Visanion.Modules.Users.Application.Abstractions.Events;
using Visanion.Modules.Users.Infrastructure.Database;

internal sealed class EventOutbox(UsersDbContext dbContext) : IEventOutbox
{
    public void Add(IIntegrationEvent integrationEvent) =>
        dbContext.Set<OutboxMessage>().Add(OutboxMessage.Create(integrationEvent));
}
