namespace Visanion.Modules.Documents.Presentation.Documents;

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
using Visanion.Modules.Documents.Application;
using Visanion.Modules.Documents.Application.Documents.UploadDocument;
using Visanion.Modules.Documents.Presentation.Documents.Requests;

internal sealed class UploadDocument : IEndpoint
{
    private const long FormOverheadBytes = 64 * 1024;

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("documents", async (
            [FromServices] ISender sender,
            [FromForm] UploadDocumentRequest request,
            IFormFile file,
            CancellationToken cancellationToken) =>
        {
            using var content = new MemoryStream();
            await file.CopyToAsync(content, cancellationToken);

            var result = await sender.Send(
                new UploadDocumentCommand(
                    request.CountryCode ?? string.Empty,
                    request.VisaTypeCode ?? string.Empty,
                    request.Kind ?? string.Empty,
                    file.FileName,
                    content.ToArray(),
                    file.ContentType),
                cancellationToken);

            return result.ToResponse();
        })
        .DisableAntiforgery()
        .WithMetadata(new RequestSizeLimitAttribute(DocumentLimits.FileMaxBytes + FormOverheadBytes))
        .RequireAuthorization(Policies.User)
        .RequireRateLimiting(RateLimitPolicies.Ai)
        .Accepts<IFormFile>("multipart/form-data")
        .Produces<Result<Guid>>(StatusCodes.Status200OK)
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
