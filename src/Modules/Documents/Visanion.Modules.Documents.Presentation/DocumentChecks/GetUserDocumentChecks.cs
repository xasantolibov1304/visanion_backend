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
using Visanion.Modules.Documents.Application.DocumentChecks.GetUserDocumentChecks;
using Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentChecks;

internal sealed class GetUserDocumentChecks : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/users/{userId:guid}/document-checks", async (
            [FromServices] ISender sender,
            Guid userId,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetUserDocumentChecksQuery(userId), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result<IReadOnlyList<DocumentCheckSummaryResponse>>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
