namespace Visanion.Common.Application.EventBus;

using Visanion.Common.Domain;

public interface IIntegrationEventHandler
{
    Task<Result> HandleAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}

public interface IIntegrationEventHandler<in TIntegrationEvent> : IIntegrationEventHandler
    where TIntegrationEvent : IIntegrationEvent
{
    Task<Result> HandleAsync(TIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);
}
