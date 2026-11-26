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
using Visanion.Modules.Users.Application.Users.GetMyProfile;

internal sealed class GetMyProfile : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("users/me", async (
            [FromServices] ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetMyProfileQuery(), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .Produces<Result<MyProfileResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
