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
using Visanion.Modules.Users.Application.Users.UpdateMyProfile;
using Visanion.Modules.Users.Presentation.Users.Requests;

internal sealed class UpdateMyProfile : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("users/me", async (
            [FromServices] ISender sender,
            [FromBody] UpdateMyProfileRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new UpdateMyProfileCommand(
                    request.FirstName,
                    request.LastName,
                    request.CountryCode,
                    request.PreferredLocale,
                    request.TimeZone),
                cancellationToken);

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
