namespace Visanion.Modules.Interviews.Presentation.Testimonials;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Application.Paging;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Interviews.Application.Testimonials.GetAllTestimonials;
using Visanion.Modules.Interviews.Presentation.Testimonials.Requests;

internal sealed class GetAllTestimonials : IEndpoint
{
    private const int DefaultRows = 20;
    private const string DefaultSortField = "updated_on_utc";
    private const int Descending = -1;

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/interviews/testimonials", async (
            [FromServices] ISender sender,
            [AsParameters] GetAllTestimonialsRequest request,
            CancellationToken cancellationToken) =>
        {
            var query = new GetAllTestimonialsQuery(
                new PagingRequest<AdminTestimonialSummaryResponse>(
                    request.First ?? 0,
                    request.Rows ?? DefaultRows,
                    request.SortField ?? DefaultSortField,
                    request.SortOrder ?? Descending),
                request.Status);

            return await sender.Send(query, cancellationToken);
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<PagedList<AdminTestimonialSummaryResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
