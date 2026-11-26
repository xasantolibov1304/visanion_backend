namespace Visanion.Modules.Catalog.Presentation.Questions;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Application.Paging;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Catalog.Application.Questions.GetQuestions;
using Visanion.Modules.Catalog.Presentation.Questions.Requests;

internal sealed class GetQuestions : IEndpoint
{
    private const int DefaultRows = 20;
    private const string DefaultSortField = "sort_order";

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/catalog/questions", async (
            [FromServices] ISender sender,
            [AsParameters] GetQuestionsRequest request,
            CancellationToken cancellationToken) =>
        {
            var query = new GetQuestionsQuery(
                new PagingRequest<QuestionSummaryResponse>(
                    request.First ?? 0,
                    request.Rows ?? DefaultRows,
                    request.SortField ?? DefaultSortField,
                    request.SortOrder ?? 1),
                new QuestionFilter(request.VisaTypeId, request.IsActive));

            return await sender.Send(query, cancellationToken);
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<PagedList<QuestionSummaryResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
