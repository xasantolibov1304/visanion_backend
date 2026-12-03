namespace Visanion.Modules.Users.Presentation.Users;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Application.Paging;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Users.Application.Users.GetUsers;
using Visanion.Modules.Users.Presentation.Users.Requests;

internal sealed class GetUsers : IEndpoint
{
    private const int DefaultRows = 20;
    private const string DefaultSortField = "created_on_utc";
    private const int Descending = -1;

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/users", async (
            [FromServices] ISender sender,
            [AsParameters] GetUsersRequest request,
            CancellationToken cancellationToken) =>
        {
            var query = new GetUsersQuery(
                new PagingRequest<AdminUserSummaryResponse>(
                    request.First ?? 0,
                    request.Rows ?? DefaultRows,
                    request.SortField ?? DefaultSortField,
                    request.SortOrder ?? Descending),
                new AdminUserFilter(request.Search, request.Role, request.IsSubscriber));

            return await sender.Send(query, cancellationToken);
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<PagedList<AdminUserSummaryResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
