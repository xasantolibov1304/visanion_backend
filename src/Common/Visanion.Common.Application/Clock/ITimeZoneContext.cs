namespace Visanion.Common.Application.Clock;

public interface ITimeZoneContext
{
    DateOnly Today();

    DateTime ToLocal(DateTime utcDateTime);

    DateTime StartOfTodayUtc();
}
