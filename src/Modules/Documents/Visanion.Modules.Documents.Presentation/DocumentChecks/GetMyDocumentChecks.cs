namespace Visanion.Modules.Documents.Presentation.DocumentChecks;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentChecks;
using Visanion.Modules.Documents.Presentation.DocumentChecks.Requests;

internal sealed class GetMyDocumentChecks : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("documents/checks", async (
            [FromServices] ISender sender,
            [AsParameters] GetMyDocumentChecksRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new GetMyDocumentChecksQuery(request.CountryCode, request.VisaTypeCode),
                cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .Produces<Result<IReadOnlyList<DocumentCheckSummaryResponse>>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
