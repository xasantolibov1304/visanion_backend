namespace Visanion.Common.Infrastructure.Clock;

using Microsoft.AspNetCore.Http;
using Visanion.Common.Application.Clock;
using Visanion.Common.Infrastructure.Authentication;

internal sealed class TimeZoneContext(
    IHttpContextAccessor httpContextAccessor,
    IDateTimeProvider dateTimeProvider) : ITimeZoneContext
{
    public DateOnly Today() => DateOnly.FromDateTime(ToLocal(dateTimeProvider.UtcNow));

    public DateTime ToLocal(DateTime utcDateTime) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc), ResolveTimeZone());

    public DateTime StartOfTodayUtc()
    {
        var localMidnight = DateTime.SpecifyKind(ToLocal(dateTimeProvider.UtcNow).Date, DateTimeKind.Unspecified);

        return TimeZoneInfo.ConvertTimeToUtc(localMidnight, ResolveTimeZone());
    }

    private TimeZoneInfo ResolveTimeZone() =>
        httpContextAccessor.HttpContext?.User.GetTimeZoneId() is { } timeZoneId
        && TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var timeZone)
            ? timeZone
            : TimeZoneInfo.Utc;
}
