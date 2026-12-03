namespace Visanion.Modules.Interviews.UnitTests.SocketTickets;

using System.Net.WebSockets;
using System.Text.Encodings.Web;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Modules.Interviews.Application.SocketTickets;
using Visanion.Modules.Interviews.Application.SocketTickets.RedeemSocketTicket;
using Visanion.Modules.Interviews.Domain.SocketTickets;
using Visanion.Modules.Interviews.Infrastructure.Authentication;

public class SocketTicketAuthenticationHandlerTests
{
    private const string Ticket = "opaque-ticket";

    private readonly FakeSender _sender = new();
    private readonly Guid _interviewId = Guid.NewGuid();

    [Fact]
    public async Task Authenticate_SignsInAsTheTicketOwner()
    {
        var userId = Guid.NewGuid();
        _sender.Reply = Result.Success(userId);

        var result = await AuthenticateAsync(Context(SocketTicketPurpose.FeedbackDiscussion));

        Assert.True(result.Succeeded);
        Assert.Equal(userId, result.Principal.GetUserId());
        Assert.True(result.Principal.IsInRole(Roles.User));
        Assert.False(result.Principal.IsInRole(Roles.Admin));
        var redeemed = Assert.Single(_sender.Commands);
        Assert.Equal(new RedeemSocketTicketCommand(Ticket, _interviewId, SocketTicketPurpose.FeedbackDiscussion), redeemed);
    }

    [Fact]
    public async Task Authenticate_WhenTheTicketIsRejected_FailsWithoutDetail()
    {
        _sender.Reply = Result.Failure<Guid>(SocketTicketErrors.Invalid);

        var result = await AuthenticateAsync(Context(SocketTicketPurpose.LiveInterview));

        Assert.False(result.Succeeded);
        Assert.DoesNotContain(SocketTicketErrors.Invalid.Code, result.Failure!.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Authenticate_WhenTheEndpointTakesNoTicket_FailsWithoutRedeeming()
    {
        var result = await AuthenticateAsync(Context(purpose: null));

        Assert.False(result.Succeeded);
        Assert.Empty(_sender.Commands);
    }

    private async Task<AuthenticateResult> AuthenticateAsync(HttpContext context)
    {
        var handler = new SocketTicketAuthenticationHandler(
            new FakeOptionsMonitor(),
            NullLoggerFactory.Instance,
            UrlEncoder.Default,
            _sender);

        await handler.InitializeAsync(
            new AuthenticationScheme(SocketTicketAuthentication.Scheme, null, typeof(SocketTicketAuthenticationHandler)),
            context);

        return await handler.AuthenticateAsync();
    }

    private DefaultHttpContext Context(SocketTicketPurpose? purpose)
    {
        var context = new DefaultHttpContext();
        context.Features.Set<IHttpWebSocketFeature>(new FakeWebSocketFeature());
        context.Request.QueryString = new QueryString($"?{SocketTicketAuthentication.QueryParameter}={Ticket}");
        context.Request.RouteValues[SocketTicketRequirement.InterviewIdRouteValue] = _interviewId.ToString();

        EndpointMetadataCollection metadata = purpose is { } value
            ? new(new SocketTicketRequirement(value))
            : new();
        context.SetEndpoint(new Endpoint(null, metadata, "socket"));

        return context;
    }

    private sealed class FakeSender : ISender
    {
        public Result<Guid> Reply { get; set; } = Result.Failure<Guid>(SocketTicketErrors.Invalid);

        public List<RedeemSocketTicketCommand> Commands { get; } = [];

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            Commands.Add((RedeemSocketTicketCommand)(object)request);
            return Task.FromResult((TResponse)(object)Reply);
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default)
            where TRequest : IRequest => throw new NotSupportedException();

        public Task<object?> Send(object request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(
            IStreamRequest<TResponse> request,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    private sealed class FakeOptionsMonitor : IOptionsMonitor<AuthenticationSchemeOptions>
    {
        public AuthenticationSchemeOptions CurrentValue { get; } = new();

        public AuthenticationSchemeOptions Get(string? name) => CurrentValue;

        public IDisposable? OnChange(Action<AuthenticationSchemeOptions, string?> listener) => null;
    }

    private sealed class FakeWebSocketFeature : IHttpWebSocketFeature
    {
        public bool IsWebSocketRequest => true;

        public Task<WebSocket> AcceptAsync(WebSocketAcceptContext context) => throw new NotSupportedException();
    }
}
