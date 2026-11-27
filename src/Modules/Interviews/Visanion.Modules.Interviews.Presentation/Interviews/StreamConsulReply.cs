namespace Visanion.Modules.Interviews.Presentation.Interviews;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.RateLimiting;
using Visanion.Modules.Interviews.Application.Interviews.StreamConsulReply;

internal sealed class StreamConsulReply : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("interviews/{id:guid}/turns/{turnId:guid}/reply", (
            [FromServices] ISender sender,
            Guid id,
            Guid turnId,
            CancellationToken cancellationToken) =>
            TypedResults.ServerSentEvents(
                sender.CreateStream(new StreamConsulReplyCommand(id, turnId), cancellationToken)))
        .RequireAuthorization(Policies.User)
        .RequireRateLimiting(RateLimitPolicies.Ai)
        .Produces<ConsulReplyEvent>(StatusCodes.Status200OK, "text/event-stream")
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status429TooManyRequests)
        .WithTags(Tags.User);
    }
}
