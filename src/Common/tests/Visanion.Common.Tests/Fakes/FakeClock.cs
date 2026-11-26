namespace Visanion.Common.Tests.Fakes;

using Visanion.Common.Application.Clock;

public sealed class FakeClock : IDateTimeProvider
{
    public DateTime UtcNow { get; set; } = new(2026, 1, 1, 9, 0, 0, DateTimeKind.Utc);
}
