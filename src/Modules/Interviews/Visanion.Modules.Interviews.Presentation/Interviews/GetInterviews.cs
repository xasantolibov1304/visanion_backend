namespace Visanion.Modules.Interviews.Presentation.Interviews;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Application.Paging;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Interviews.Application.Interviews.GetInterviews;
using Visanion.Modules.Interviews.Presentation.Interviews.Requests;

internal sealed class GetInterviews : IEndpoint
{
    private const int DefaultRows = 20;
    private const string DefaultSortField = "started_on_utc";
    private const int Descending = -1;

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/interviews", async (
            [FromServices] ISender sender,
            [AsParameters] GetInterviewsRequest request,
            CancellationToken cancellationToken) =>
        {
            var query = new GetInterviewsQuery(
                new PagingRequest<AdminInterviewSummaryResponse>(
                    request.First ?? 0,
                    request.Rows ?? DefaultRows,
                    request.SortField ?? DefaultSortField,
                    request.SortOrder ?? Descending),
                new AdminInterviewFilter(request.UserId, request.VisaTypeCode, request.Status));

            return await sender.Send(query, cancellationToken);
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<PagedList<AdminInterviewSummaryResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
