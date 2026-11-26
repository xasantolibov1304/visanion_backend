namespace Visanion.Modules.Catalog.Presentation.PromptVersions;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Catalog.Application.PromptVersions.CreatePromptVersion;
using Visanion.Modules.Catalog.Presentation.PromptVersions.Requests;

internal sealed class CreatePromptVersion : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("admin/catalog/prompt-versions", async (
            [FromServices] ISender sender,
            [FromBody] CreatePromptVersionRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new CreatePromptVersionCommand(request.Purpose, request.VisaTypeId, request.Text, request.Description),
                cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result<Guid>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
