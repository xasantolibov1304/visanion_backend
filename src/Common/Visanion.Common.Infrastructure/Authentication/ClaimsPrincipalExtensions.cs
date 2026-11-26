namespace Visanion.Common.Infrastructure.Authentication;

using System.Security.Claims;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirstValue(TokenClaims.Subject), out var userId) ? userId : null;

    public static string? GetTimeZoneId(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(TokenClaims.TimeZone);
}
