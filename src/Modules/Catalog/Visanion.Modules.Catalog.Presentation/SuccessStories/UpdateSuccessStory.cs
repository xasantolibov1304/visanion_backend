namespace Visanion.Modules.Catalog.Presentation.SuccessStories;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Catalog.Application.SuccessStories.UpdateSuccessStory;
using Visanion.Modules.Catalog.Presentation.SuccessStories.Requests;

internal sealed class UpdateSuccessStory : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("admin/catalog/success-stories/{id:guid}", async (
            [FromServices] ISender sender,
            Guid id,
            [FromBody] UpdateSuccessStoryRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new UpdateSuccessStoryCommand(
                    id,
                    request.VisaTypeId,
                    request.SortOrder,
                    request.HasApplicantConsent,
                    request.IsPublished,
                    request.Cities,
                    request.Titles,
                    request.Bodies),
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
