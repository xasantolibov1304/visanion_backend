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
using Visanion.Modules.Catalog.Application.OnboardingQuestions.GetAllOnboardingQuestions;

internal sealed class GetAllOnboardingQuestions : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/catalog/onboarding-questions", async (
            [FromServices] ISender sender,
            [FromQuery] Guid visaTypeId,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetAllOnboardingQuestionsQuery(visaTypeId), cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result<IReadOnlyList<OnboardingQuestionSummaryResponse>>>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
