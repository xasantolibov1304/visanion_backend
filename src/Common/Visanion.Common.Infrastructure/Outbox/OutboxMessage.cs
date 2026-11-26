namespace Visanion.Common.Infrastructure.Outbox;

using Visanion.Common.Application.EventBus;
using Visanion.Common.Infrastructure.EventBus;

public sealed class OutboxMessage
{
    private OutboxMessage()
    {
    }

    public Guid Id { get; private set; }

    public string Type { get; private set; } = string.Empty;

    public string Content { get; private set; } = string.Empty;

    public DateTime OccurredOnUtc { get; private set; }

    public DateTime? ProcessedOnUtc { get; }

    public int AttemptCount { get; }

    public string? Error { get; }

    public static OutboxMessage Create(IIntegrationEvent integrationEvent) =>
        new()
        {
            Id = integrationEvent.Id,
            Type = IntegrationEventSerializer.TypeName(integrationEvent.GetType()),
            Content = IntegrationEventSerializer.Serialize(integrationEvent),
            OccurredOnUtc = integrationEvent.OccurredOnUtc
        };
}
