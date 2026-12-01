namespace Visanion.Modules.Billing.Presentation.UsageLimits;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Billing.Application.UsageLimits;
using Visanion.Modules.Billing.Application.UsageLimits.GetUsageLimits;

internal sealed class GetUsageLimits : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/billing/limits", async (
            [FromServices] ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetUsageLimitsQuery(), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result<UsageLimitsResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
