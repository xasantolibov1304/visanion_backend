namespace Visanion.Modules.Users.Presentation.Sessions;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.RateLimiting;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Users.Application.Sessions;
using Visanion.Modules.Users.Application.Sessions.RefreshSession;
using Visanion.Modules.Users.Presentation.Sessions.Requests;

internal sealed class RefreshSession : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/refresh", async (
            [FromServices] ISender sender,
            [FromBody] RefreshTokenRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new RefreshSessionCommand(request.RefreshToken), cancellationToken);

            return result.ToResponse();
        })
        .RequireRateLimiting(RateLimitPolicies.Authentication)
        .Produces<Result<TokenResponse>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status429TooManyRequests)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Public);
    }
}
