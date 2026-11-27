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
using Visanion.Modules.Billing.Application.BillingAccounts.GetUserBilling;

internal sealed class GetUserBilling : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/billing/users/{userId:guid}", async (
            [FromServices] ISender sender,
            Guid userId,
            [FromQuery] string? locale,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetUserBillingQuery(userId, locale ?? Locales.Default), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result<BillingSummaryResponse>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
