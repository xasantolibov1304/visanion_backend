namespace Visanion.Modules.Interviews.Presentation.Interviews;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Application.Paging;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Interviews.Application.Interviews.GetMyInterviews;
using Visanion.Modules.Interviews.Presentation.Interviews.Requests;

internal sealed class GetMyInterviews : IEndpoint
{
    private const int DefaultRows = 10;
    private const string DefaultSortField = "started_on_utc";
    private const int Descending = -1;

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("interviews", async (
            [FromServices] ISender sender,
            [AsParameters] GetMyInterviewsRequest request,
            CancellationToken cancellationToken) =>
        {
            var query = new GetMyInterviewsQuery(
                new PagingRequest<InterviewSummaryResponse>(
                    request.First ?? 0,
                    request.Rows ?? DefaultRows,
                    request.SortField ?? DefaultSortField,
                    request.SortOrder ?? Descending),
                new InterviewFilter(request.VisaTypeCode, request.Status));

            return await sender.Send(query, cancellationToken);
        })
        .RequireAuthorization(Policies.User)
        .Produces<PagedList<InterviewSummaryResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.User);
    }
}
