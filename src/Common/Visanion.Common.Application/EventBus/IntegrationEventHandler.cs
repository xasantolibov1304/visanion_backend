namespace Visanion.Common.Application.EventBus;

using Visanion.Common.Domain;

public abstract class IntegrationEventHandler<TIntegrationEvent> : IIntegrationEventHandler<TIntegrationEvent>
    where TIntegrationEvent : IIntegrationEvent
{
    public abstract Task<Result> HandleAsync(
        TIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default);

    public Task<Result> HandleAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        HandleAsync((TIntegrationEvent)integrationEvent, cancellationToken);
}
