namespace Visanion.Modules.Users.Presentation.Accounts;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.RateLimiting;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Users.Application.Accounts.Register;
using Visanion.Modules.Users.Presentation.Accounts.Requests;

internal sealed class Register : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/register", async (
            [FromServices] ISender sender,
            [FromBody] RegisterRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new RegisterCommand(request.Email, request.Password), cancellationToken);

            return result.ToResponse();
        })
        .RequireRateLimiting(RateLimitPolicies.Authentication)
        .Produces<Result<Guid>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status429TooManyRequests)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Public);
    }
}
