namespace Visanion.Common.Tests.Infrastructure.Authentication;

using System.Net.WebSockets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Visanion.Common.Infrastructure.Authentication;

public class WebSocketAccessTokenTests
{
    [Fact]
    public void Read_TakesTheTokenFromTheQueryOfAWebSocketRequest()
    {
        var context = Context(isWebSocket: true, "?access_token=abc");

        Assert.Equal("abc", WebSocketAccessToken.Read(context));
    }

    [Fact]
    public void Read_IgnoresTheQueryOfAnOrdinaryRequest()
    {
        var context = Context(isWebSocket: false, "?access_token=abc");

        Assert.Null(WebSocketAccessToken.Read(context));
    }

    private static DefaultHttpContext Context(bool isWebSocket, string query)
    {
        var context = new DefaultHttpContext();
        context.Request.QueryString = new QueryString(query);
        context.Features.Set<IHttpWebSocketFeature>(new FakeWebSocketFeature(isWebSocket));
        return context;
    }

    private sealed class FakeWebSocketFeature(bool isWebSocketRequest) : IHttpWebSocketFeature
    {
        public bool IsWebSocketRequest { get; } = isWebSocketRequest;

        public Task<WebSocket> AcceptAsync(WebSocketAcceptContext context) => throw new NotSupportedException();
    }
}
