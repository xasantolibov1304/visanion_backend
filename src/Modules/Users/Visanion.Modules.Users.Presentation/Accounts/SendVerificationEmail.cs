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
using Visanion.Modules.Users.Application.Accounts.SendVerificationEmail;
using Visanion.Modules.Users.Presentation.Accounts.Requests;

internal sealed class SendVerificationEmail : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/verification-email", async (
            [FromServices] ISender sender,
            [FromBody] SendVerificationEmailRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new SendVerificationEmailCommand(request.Email), cancellationToken);

            return result.ToResponse();
        })
        .RequireRateLimiting(RateLimitPolicies.Authentication)
        .Produces<Result>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status429TooManyRequests)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Public);
    }
}
