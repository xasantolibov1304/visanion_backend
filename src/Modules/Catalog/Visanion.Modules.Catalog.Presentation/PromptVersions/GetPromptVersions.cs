namespace Visanion.Modules.Catalog.Presentation.PromptVersions;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Application.Paging;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Catalog.Application.PromptVersions.GetPromptVersions;
using Visanion.Modules.Catalog.Presentation.PromptVersions.Requests;

internal sealed class GetPromptVersions : IEndpoint
{
    private const int DefaultRows = 20;
    private const string DefaultSortField = "created_on_utc";

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/catalog/prompt-versions", async (
            [FromServices] ISender sender,
            [AsParameters] GetPromptVersionsRequest request,
            CancellationToken cancellationToken) =>
        {
            var query = new GetPromptVersionsQuery(
                new PagingRequest<PromptVersionSummaryResponse>(
                    request.First ?? 0,
                    request.Rows ?? DefaultRows,
                    request.SortField ?? DefaultSortField,
                    request.SortOrder ?? -1),
                new PromptVersionFilter(request.Purpose, request.VisaTypeId, request.Status));

            return await sender.Send(query, cancellationToken);
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<PagedList<PromptVersionSummaryResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
