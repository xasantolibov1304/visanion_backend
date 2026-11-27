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
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Application.Interviews.TranscribeAnswer;

internal sealed class TranscribeAnswer : IEndpoint
{
    private const long FormOverheadBytes = 64 * 1024;

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("interviews/{id:guid}/transcriptions", async (
            [FromServices] ISender sender,
            Guid id,
            IFormFile audio,
            CancellationToken cancellationToken) =>
        {
            using var content = new MemoryStream();
            await audio.CopyToAsync(content, cancellationToken);

            var result = await sender.Send(
                new TranscribeAnswerCommand(id, content.ToArray(), audio.ContentType),
                cancellationToken);

            return result.ToResponse();
        })
        .DisableAntiforgery()
        .WithMetadata(new RequestSizeLimitAttribute(InterviewLimits.AudioMaxBytes + FormOverheadBytes))
        .RequireAuthorization(Policies.User)
        .RequireRateLimiting(RateLimitPolicies.Ai)
        .Accepts<IFormFile>("multipart/form-data")
        .Produces<Result<TranscriptResponse>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status403Forbidden)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status413PayloadTooLarge)
        .Produces(StatusCodes.Status429TooManyRequests)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
