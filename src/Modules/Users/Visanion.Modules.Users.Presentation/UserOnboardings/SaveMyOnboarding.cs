namespace Visanion.Modules.Users.Presentation.UserOnboardings;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Users.Application.UserOnboardings.SaveMyOnboarding;
using Visanion.Modules.Users.Presentation.UserOnboardings.Requests;

internal sealed class SaveMyOnboarding : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("users/me/onboarding", async (
            [FromServices] ISender sender,
            [FromBody] SaveMyOnboardingRequest request,
            CancellationToken cancellationToken) =>
        {
            var command = new SaveMyOnboardingCommand
            {
                VisaTypeId = request.VisaTypeId,
                Ds160Status = request.Ds160Status,
                InterviewBooking = request.InterviewBooking,
                InterviewDate = request.InterviewDate,
                ReadyDocuments = request.ReadyDocuments,
                PreviousVisaOutcome = request.PreviousVisaOutcome,
                RefusalCount = request.RefusalCount,
                LastRefusedOn = request.LastRefusedOn,
                EnglishLevel = request.EnglishLevel,
                Concerns = request.Concerns
            };

            var result = await sender.Send(command, cancellationToken);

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
