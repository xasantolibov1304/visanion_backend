namespace Visanion.Modules.Billing.Presentation.Packages;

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
using Visanion.Modules.Billing.Application.Packages.GetPackages;

internal sealed class GetPackages : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("billing/packages", async (
            [FromServices] ISender sender,
            [FromQuery] string? locale,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetPackagesQuery(locale ?? Locales.Default), cancellationToken);

            return result.ToResponse();
        })
        .RequireRateLimiting(RateLimitPolicies.Public)
        .Produces<Result<IReadOnlyList<PackageResponse>>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status429TooManyRequests)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Public);
    }
}
