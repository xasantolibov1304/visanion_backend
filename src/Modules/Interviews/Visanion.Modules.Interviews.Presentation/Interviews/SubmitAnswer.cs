namespace Visanion.Modules.Interviews.Presentation.Interviews;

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
using Visanion.Modules.Interviews.Application.Interviews.SubmitAnswer;
using Visanion.Modules.Interviews.Presentation.Interviews.Requests;

internal sealed class SubmitAnswer : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("interviews/{id:guid}/answers", async (
            [FromServices] ISender sender,
            Guid id,
            [FromBody] SubmitAnswerRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new SubmitAnswerCommand(id, request.Text), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .RequireRateLimiting(RateLimitPolicies.Ai)
        .Produces<Result<SubmitAnswerResponse>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status429TooManyRequests)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
