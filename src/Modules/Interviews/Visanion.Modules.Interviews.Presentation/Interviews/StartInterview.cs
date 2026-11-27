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
using Visanion.Modules.Interviews.Application.Interviews.StartInterview;
using Visanion.Modules.Interviews.Presentation.Interviews.Requests;

internal sealed class StartInterview : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("interviews", async (
            [FromServices] ISender sender,
            [FromBody] StartInterviewRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new StartInterviewCommand(
                    request.CountryCode,
                    request.VisaTypeCode,
                    request.Language,
                    request.FeedbackLanguage ?? request.Language,
                    request.Difficulty,
                    request.Mode),
                cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .RequireRateLimiting(RateLimitPolicies.Ai)
        .Produces<Result<StartInterviewResponse>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status403Forbidden)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status429TooManyRequests)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
