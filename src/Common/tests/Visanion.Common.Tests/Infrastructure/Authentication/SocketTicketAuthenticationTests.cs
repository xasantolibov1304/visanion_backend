namespace Visanion.Common.Tests.Infrastructure.Authentication;

using System.Net.WebSockets;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Visanion.Common.Infrastructure.Authentication;

public class SocketTicketAuthenticationTests
{
    [Fact]
    public void SelectScheme_ForwardsASocketRequestWithATicket()
    {
        var context = Context(isWebSocket: true, "?ticket=abc");

        Assert.Equal(SocketTicketAuthentication.Scheme, SocketTicketAuthentication.SelectScheme(context));
    }

    [Theory]
    [InlineData(true, "?access_token=abc")]
    [InlineData(true, "?ticket=")]
    [InlineData(false, "?ticket=abc")]
    public void SelectScheme_KeepsEverythingElseOnTheBearerScheme(bool isWebSocket, string query)
    {
        Assert.Null(SocketTicketAuthentication.SelectScheme(Context(isWebSocket, query)));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("true", "abc")]
    [InlineData("false", null)]
    public async Task BearerScheme_ReadsTheQueryAccessTokenOnlyWhileItIsAllowed(string? allowed, string? expected)
    {
        var options = JwtOptions(allowed);
        var context = Context(isWebSocket: true, "?access_token=abc");
        var received = new MessageReceivedContext(
            context,
            new AuthenticationScheme(JwtBearerDefaults.AuthenticationScheme, null, typeof(JwtBearerHandler)),
            options);

        await options.Events.MessageReceived(received);

        Assert.Equal(expected, received.Token);
        Assert.Equal(SocketTicketAuthentication.Scheme, options.ForwardDefaultSelector!(Context(isWebSocket: true, "?ticket=x")));
    }

    private static JwtBearerOptions JwtOptions(string? allowWebSocketAccessToken)
    {
        var settings = new Dictionary<string, string?>
        {
            ["Authentication:Authority"] = "http://localhost:8080/realms/visanion",
            ["Authentication:Audience"] = "visanion-api",
            ["Authentication:RequireHttpsMetadata"] = "false"
        };

        if (allowWebSocketAccessToken is not null)
        {
            settings["Authentication:AllowWebSocketAccessToken"] = allowWebSocketAccessToken;
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();

        return new ServiceCollection()
            .AddLogging()
            .AddAuthenticationAndAuthorization(configuration)
            .BuildServiceProvider()
            .GetRequiredService<IOptionsMonitor<JwtBearerOptions>>()
            .Get(JwtBearerDefaults.AuthenticationScheme);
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
