namespace Visanion.Modules.Catalog.Presentation.VisaTypes;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Localization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.RateLimiting;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Catalog.Application.VisaTypes.GetVisaTypes;

internal sealed class GetVisaTypes : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("catalog/countries/{countryCode}/visa-types", async (
            [FromServices] ISender sender,
            string countryCode,
            [FromQuery] string? locale,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new GetVisaTypesQuery(countryCode.ToUpperInvariant(), locale ?? Locales.Default),
                cancellationToken);

            return result.ToResponse();
        })
        .RequireRateLimiting(RateLimitPolicies.Public)
        .Produces<Result<IReadOnlyList<VisaTypeResponse>>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status429TooManyRequests)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Public);
    }
}
