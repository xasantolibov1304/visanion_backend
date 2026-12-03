namespace Visanion.Modules.Interviews.Presentation.SocketTickets;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.RateLimiting;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Interviews.Application.SocketTickets.IssueSocketTicket;
using Visanion.Modules.Interviews.Presentation.SocketTickets.Requests;

internal sealed class IssueSocketTicket : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("interviews/{id:guid}/socket-tickets", async (
            [FromServices] ISender sender,
            Guid id,
            [FromBody] IssueSocketTicketRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new IssueSocketTicketCommand(id, request.Purpose), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .RequireRateLimiting(RateLimitPolicies.Ai)
        .Produces<Result<SocketTicketResponse>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status429TooManyRequests)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
