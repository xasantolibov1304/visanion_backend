namespace Visanion.Modules.Catalog.Presentation.VisaTypes;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Catalog.Application.VisaTypes.CreateVisaType;
using Visanion.Modules.Catalog.Presentation.VisaTypes.Requests;

internal sealed class CreateVisaType : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("admin/catalog/visa-types", async (
            [FromServices] ISender sender,
            [FromBody] CreateVisaTypeRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new CreateVisaTypeCommand(request.CountryId, request.Code, request.Names, request.RequiredDocumentTypes ?? []),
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
