namespace Visanion.Common.Infrastructure.Authentication;

using Microsoft.AspNetCore.Http;

internal static class WebSocketAccessToken
{
    internal const string QueryParameter = "access_token";

    internal static string? Read(HttpContext httpContext) =>
        httpContext.WebSockets.IsWebSocketRequest
        && httpContext.Request.Query.TryGetValue(QueryParameter, out var token)
        && !string.IsNullOrWhiteSpace(token)
            ? token.ToString()
            : null;
}
