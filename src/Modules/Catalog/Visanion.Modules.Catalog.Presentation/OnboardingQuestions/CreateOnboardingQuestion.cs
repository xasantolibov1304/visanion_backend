namespace Visanion.Modules.Catalog.Presentation.OnboardingQuestions;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Catalog.Application.OnboardingQuestions.CreateOnboardingQuestion;
using Visanion.Modules.Catalog.Presentation.OnboardingQuestions.Requests;

internal sealed class CreateOnboardingQuestion : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("admin/catalog/onboarding-questions", async (
            [FromServices] ISender sender,
            [FromBody] CreateOnboardingQuestionRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new CreateOnboardingQuestionCommand(
                    request.VisaTypeId,
                    request.Key,
                    request.AnswerType,
                    request.IsRequired,
                    request.SortOrder,
                    request.Texts),
                cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result<Guid>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces<Result>(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
