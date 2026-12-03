namespace Visanion.Modules.Catalog.Presentation.DocumentTypes;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Catalog.Application.DocumentTypes.CreateDocumentType;
using Visanion.Modules.Catalog.Presentation.DocumentTypes.Requests;

internal sealed class CreateDocumentType : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("admin/catalog/document-types", async (
            [FromServices] ISender sender,
            [FromBody] CreateDocumentTypeRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new CreateDocumentTypeCommand(
                    request.Code,
                    request.Category,
                    request.SortOrder,
                    request.AllowsMultipleFiles,
                    request.Names),
                cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result<Guid>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
