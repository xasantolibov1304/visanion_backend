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
using Visanion.Modules.Catalog.Application.PromptVersions.UpdatePromptVersion;
using Visanion.Modules.Catalog.Presentation.PromptVersions.Requests;

internal sealed class UpdatePromptVersion : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("admin/catalog/prompt-versions/{id:guid}", async (
            [FromServices] ISender sender,
            Guid id,
            [FromBody] UpdatePromptVersionRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new UpdatePromptVersionCommand(id, request.Text, request.Description),
                cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
