namespace Visanion.Modules.Users.Presentation.Users;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Users.Application.Users.DeleteMyAccount;

internal sealed class DeleteMyAccount : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("users/me", async (
            [FromServices] ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new DeleteMyAccountCommand(), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .Produces<Result>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
