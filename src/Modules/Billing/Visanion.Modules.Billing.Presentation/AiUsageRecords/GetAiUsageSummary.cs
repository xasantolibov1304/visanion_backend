namespace Visanion.Modules.Billing.Presentation.AiUsageRecords;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Billing.Application.AiUsageRecords.GetAiUsageSummary;

internal sealed class GetAiUsageSummary : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/billing/ai-usage", async (
            [FromServices] ISender sender,
            [FromQuery] DateOnly from,
            [FromQuery] DateOnly to,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetAiUsageSummaryQuery(from, to), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result<IReadOnlyList<AiUsageSummaryResponse>>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
