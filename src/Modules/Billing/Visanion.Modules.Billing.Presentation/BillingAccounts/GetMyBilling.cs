namespace Visanion.Modules.Billing.Presentation.BillingAccounts;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Common.Application.Localization;
using Visanion.Modules.Billing.Application.BillingAccounts;
using Visanion.Modules.Billing.Application.BillingAccounts.GetMyBilling;

internal sealed class GetMyBilling : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("billing/me", async (
            [FromServices] ISender sender,
            [FromQuery] string? locale,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetMyBillingQuery(locale ?? Locales.Default), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .Produces<Result<BillingSummaryResponse>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
