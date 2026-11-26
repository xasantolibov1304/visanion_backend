namespace Visanion.Common.Infrastructure.EventBus;

using System.Text.Json;
using Visanion.Common.Application.EventBus;

internal static class IntegrationEventSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    internal static string TypeName(Type eventType) => $"{eventType.FullName}, {eventType.Assembly.GetName().Name}";

    internal static string Serialize(IIntegrationEvent integrationEvent) =>
        JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType(), Options);

    internal static Type? ResolveType(string typeName) =>
        Type.GetType(typeName, throwOnError: false) is { IsAbstract: false } type
        && type.IsAssignableTo(typeof(IIntegrationEvent))
            ? type
            : null;

    internal static IIntegrationEvent Deserialize(string content, Type eventType) =>
        JsonSerializer.Deserialize(content, eventType, Options) as IIntegrationEvent
        ?? throw new JsonException($"Outbox content could not be read as {eventType.Name}");
}
