namespace Visanion.Common.Infrastructure.Authentication;

using System.Security.Claims;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue(SupabaseClaims.Subject), out var userId) ? userId : null;

    public static string? GetTimeZoneId(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(SupabaseClaims.TimeZone);
}
