namespace Visanion.Common.Infrastructure.Authentication;

using Microsoft.AspNetCore.Http;

public static class SocketTicketAuthentication
{
    public const string Scheme = "SocketTicket";

    public const string QueryParameter = "ticket";

    public static string? ReadTicket(HttpContext httpContext) =>
        httpContext.WebSockets.IsWebSocketRequest
        && httpContext.Request.Query.TryGetValue(QueryParameter, out var ticket)
        && !string.IsNullOrWhiteSpace(ticket)
            ? ticket.ToString()
            : null;

    internal static string? SelectScheme(HttpContext httpContext) =>
        ReadTicket(httpContext) is null ? null : Scheme;
}
