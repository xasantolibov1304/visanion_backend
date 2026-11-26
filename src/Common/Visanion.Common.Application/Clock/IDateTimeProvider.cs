namespace Visanion.Common.Application.Clock;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
