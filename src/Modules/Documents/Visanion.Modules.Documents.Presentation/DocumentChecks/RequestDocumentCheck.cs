namespace Visanion.Modules.Documents.Presentation.DocumentChecks;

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
using Visanion.Modules.Documents.Application.DocumentChecks.RequestDocumentCheck;
using Visanion.Modules.Documents.Presentation.DocumentChecks.Requests;

internal sealed class RequestDocumentCheck : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("documents/checks", async (
            [FromServices] ISender sender,
            [FromBody] RequestDocumentCheckRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new RequestDocumentCheckCommand(request.CountryCode, request.VisaTypeCode, request.Language),
                cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .RequireRateLimiting(RateLimitPolicies.Ai)
        .Produces<Result<Guid>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status403Forbidden)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status429TooManyRequests)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
