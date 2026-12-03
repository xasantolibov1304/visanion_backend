namespace Visanion.Modules.Interviews.Presentation.FeedbackReports;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.RateLimiting;
using Visanion.Modules.Interviews.Application.FeedbackReports.DiscussMyFeedback;
using Visanion.Modules.Interviews.Application.SocketTickets;
using Visanion.Modules.Interviews.Domain.SocketTickets;
using Visanion.Modules.Interviews.Presentation.Interviews.Live;

internal sealed class DiscussMyFeedback : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("interviews/{id:guid}/feedback/discussion", async (
            HttpContext httpContext,
            [FromServices] ISender sender,
            Guid id,
            CancellationToken cancellationToken) =>
        {
            if (!httpContext.WebSockets.IsWebSocketRequest)
            {
                return Results.BadRequest();
            }

            using var socket = await httpContext.WebSockets.AcceptWebSocketAsync();
            var channel = new WebSocketFeedbackDiscussionChannel(socket);

            var result = await sender.Send(new DiscussMyFeedbackCommand(id, channel), cancellationToken);
            if (result.IsFailure)
            {
                await channel.SendEventAsync(FeedbackDiscussionEvent.Failed(result.Error), cancellationToken);
            }

            await channel.CloseAsync(cancellationToken);

            return Results.Empty;
        })
        .WithMetadata(new SocketTicketRequirement(SocketTicketPurpose.FeedbackDiscussion))
        .RequireAuthorization(Policies.User)
        .RequireRateLimiting(RateLimitPolicies.Ai)
        .Produces(StatusCodes.Status101SwitchingProtocols)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status429TooManyRequests)
        .WithTags(Tags.User);
    }
}
