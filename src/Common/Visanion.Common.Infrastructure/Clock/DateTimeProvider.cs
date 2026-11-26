namespace Visanion.Common.Infrastructure.Clock;

using Visanion.Common.Application.Clock;

internal sealed class DateTimeProvider(TimeProvider timeProvider) : IDateTimeProvider
{
    public DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;
}
