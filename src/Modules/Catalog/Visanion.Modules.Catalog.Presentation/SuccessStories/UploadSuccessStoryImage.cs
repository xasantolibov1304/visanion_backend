namespace Visanion.Modules.Catalog.Presentation.SuccessStories;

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
using Visanion.Modules.Catalog.Application.SuccessStories;
using Visanion.Modules.Catalog.Application.SuccessStories.UploadSuccessStoryImage;

internal sealed class UploadSuccessStoryImage : IEndpoint
{
    private const long FormOverheadBytes = 64 * 1024;

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("admin/catalog/success-stories/{id:guid}/image", async (
            [FromServices] ISender sender,
            Guid id,
            IFormFile file,
            CancellationToken cancellationToken) =>
        {
            using var content = new MemoryStream();
            await file.CopyToAsync(content, cancellationToken);

            var result = await sender.Send(
                new UploadSuccessStoryImageCommand(id, content.ToArray(), file.ContentType),
                cancellationToken);

            return result.ToResponse();
        })
        .DisableAntiforgery()
        .WithMetadata(new RequestSizeLimitAttribute(SuccessStoryLimits.ImageMaxBytes + FormOverheadBytes))
        .RequireAuthorization(Policies.Admin)
        .RequireRateLimiting(RateLimitPolicies.Public)
        .Accepts<IFormFile>("multipart/form-data")
        .Produces<Result>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status413PayloadTooLarge)
        .Produces(StatusCodes.Status429TooManyRequests)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
