namespace Visanion.Modules.Documents.Application.Abstractions.Events;

using Visanion.Common.Application.EventBus;

public interface IEventOutbox
{
    void Add(IIntegrationEvent integrationEvent);
}
