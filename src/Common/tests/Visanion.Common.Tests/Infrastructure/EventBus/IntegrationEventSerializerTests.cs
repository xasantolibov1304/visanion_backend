namespace Visanion.Common.Tests.Infrastructure.EventBus;

using Visanion.Common.Infrastructure.EventBus;
using Visanion.Common.Infrastructure.Outbox;

public class IntegrationEventSerializerTests
{
    private static readonly SampleIntegrationEvent Event = new(
        Guid.NewGuid(),
        new DateTime(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc),
        Guid.NewGuid(),
        "F-1");

    [Fact]
    public void OutboxMessage_RoundTripsTheEvent()
    {
        var message = OutboxMessage.Create(Event);

        var eventType = IntegrationEventSerializer.ResolveType(message.Type);
        var restored = IntegrationEventSerializer.Deserialize(message.Content, eventType!);

        Assert.Equal(Event.Id, message.Id);
        Assert.Equal(Event.OccurredOnUtc, message.OccurredOnUtc);
        Assert.Equal(Event, restored);
    }

    [Fact]
    public void TypeName_DoesNotContainTheAssemblyVersion()
    {
        var typeName = IntegrationEventSerializer.TypeName(typeof(SampleIntegrationEvent));

        Assert.DoesNotContain("Version=", typeName, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("System.IO.FileInfo, System.IO.FileSystem")]
    [InlineData("Visanion.Common.Application.EventBus.IntegrationEvent, Visanion.Common.Application")]
    [InlineData("Missing.Type, Missing.Assembly")]
    public void ResolveType_RejectsTypesThatAreNotConcreteEvents(string typeName) =>
        Assert.Null(IntegrationEventSerializer.ResolveType(typeName));
}
