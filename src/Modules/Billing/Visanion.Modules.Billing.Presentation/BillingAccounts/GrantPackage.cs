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
using Visanion.Modules.Billing.Application.BillingAccounts.GrantPackage;
using Visanion.Modules.Billing.Presentation.BillingAccounts.Requests;

internal sealed class GrantPackage : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("admin/billing/users/{userId:guid}/entitlements", async (
            [FromServices] ISender sender,
            Guid userId,
            [FromBody] GrantPackageRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GrantPackageCommand(userId, request.PackageId), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result<Guid>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
