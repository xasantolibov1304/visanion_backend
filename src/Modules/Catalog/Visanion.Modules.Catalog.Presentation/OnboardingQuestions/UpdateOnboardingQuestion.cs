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
using Visanion.Modules.Catalog.Application.OnboardingQuestions.UpdateOnboardingQuestion;
using Visanion.Modules.Catalog.Presentation.OnboardingQuestions.Requests;

internal sealed class UpdateOnboardingQuestion : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("admin/catalog/onboarding-questions/{id:guid}", async (
            [FromServices] ISender sender,
            Guid id,
            [FromBody] UpdateOnboardingQuestionRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new UpdateOnboardingQuestionCommand(id, request.IsRequired, request.SortOrder, request.IsActive, request.Texts),
                cancellationToken);

            return result.ToResponse();
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<Result>(StatusCodes.Status200OK)
        .Produces<Result>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces<Result>(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
