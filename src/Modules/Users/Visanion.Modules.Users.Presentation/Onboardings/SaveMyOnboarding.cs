namespace Visanion.Modules.Users.Presentation.Onboardings;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Users.Application.Onboardings.SaveMyOnboarding;
using Visanion.Modules.Users.Presentation.Onboardings.Requests;

internal sealed class SaveMyOnboarding : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("users/me/onboardings/{visaTypeId:guid}", async (
            [FromServices] ISender sender,
            Guid visaTypeId,
            [FromBody] SaveMyOnboardingRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new SaveMyOnboardingCommand(visaTypeId, request.Answers), cancellationToken);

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
