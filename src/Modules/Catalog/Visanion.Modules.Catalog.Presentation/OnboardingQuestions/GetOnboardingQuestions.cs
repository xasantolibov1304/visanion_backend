namespace Visanion.Modules.Catalog.Presentation.OnboardingQuestions;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Application.Localization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Catalog.Application.OnboardingQuestions.GetOnboardingQuestions;

internal sealed class GetOnboardingQuestions : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("catalog/visa-types/{visaTypeId:guid}/onboarding-questions", async (
            [FromServices] ISender sender,
            Guid visaTypeId,
            [FromQuery] string? locale,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new GetOnboardingQuestionsQuery(visaTypeId, locale ?? Locales.Default),
                cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.User)
        .Produces<Result<IReadOnlyList<OnboardingQuestionResponse>>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
