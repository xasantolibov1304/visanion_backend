namespace Visanion.Modules.Catalog.Presentation.Questions;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Common.Presentation.Results;
using Visanion.Modules.Catalog.Application.Questions.UpdateQuestion;
using Visanion.Modules.Catalog.Presentation.Questions.Requests;

internal sealed class UpdateQuestion : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("admin/catalog/questions/{id:guid}", async (
            [FromServices] ISender sender,
            Guid id,
            [FromBody] UpdateQuestionRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(
                new UpdateQuestionCommand(id, request.SortOrder, request.IsActive, request.Texts),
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
