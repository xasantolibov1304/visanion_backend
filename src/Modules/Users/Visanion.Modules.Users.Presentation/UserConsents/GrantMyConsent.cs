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
using Visanion.Modules.Users.Application.UserConsents.GrantMyConsent;
using Visanion.Modules.Users.Presentation.UserConsents.Requests;

internal sealed class GrantMyConsent : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/me/consents", async (
            [FromServices] ISender sender,
            [FromBody] GrantMyConsentRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GrantMyConsentCommand(request.Type, request.Version), cancellationToken);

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
