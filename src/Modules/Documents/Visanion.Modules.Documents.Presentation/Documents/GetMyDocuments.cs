namespace Visanion.Modules.Documents.Presentation.Documents;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Documents.Application.Documents.GetMyDocuments;
using Visanion.Modules.Documents.Presentation.Documents.Requests;

internal sealed class GetMyDocuments : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("documents", async (
            [FromServices] ISender sender,
            [AsParameters] GetMyDocumentsRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetMyDocumentsQuery(request.CountryCode, request.VisaTypeCode), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .Produces<Result<IReadOnlyList<DocumentSummaryResponse>>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
