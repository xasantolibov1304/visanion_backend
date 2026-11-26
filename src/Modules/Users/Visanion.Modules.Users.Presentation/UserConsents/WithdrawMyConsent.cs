namespace Visanion.Modules.Users.Presentation.UserConsents;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Users.Application.UserConsents.WithdrawMyConsent;
using Visanion.Modules.Users.Domain.UserConsents;

internal sealed class WithdrawMyConsent : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("users/me/consents/{type}", async (
            [FromServices] ISender sender,
            ConsentType type,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new WithdrawMyConsentCommand(type), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .Produces<Result>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
