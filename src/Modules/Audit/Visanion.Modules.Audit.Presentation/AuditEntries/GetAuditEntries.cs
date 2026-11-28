namespace Visanion.Modules.Audit.Presentation.AuditEntries;

using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Application.Paging;
using Visanion.Common.Presentation.Endpoints;
using Visanion.Modules.Audit.Application.AuditEntries.GetAuditEntries;
using Visanion.Modules.Audit.Presentation.AuditEntries.Requests;

internal sealed class GetAuditEntries : IEndpoint
{
    private const int DefaultRows = 20;
    private const string DefaultSortField = "occurred_on_utc";
    private const int Descending = -1;

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("admin/audit-entries", async (
            [FromServices] ISender sender,
            [AsParameters] GetAuditEntriesRequest request,
            CancellationToken cancellationToken) =>
        {
            var query = new GetAuditEntriesQuery(
                new PagingRequest<AuditEntryResponse>(
                    request.First ?? 0,
                    request.Rows ?? DefaultRows,
                    request.SortField ?? DefaultSortField,
                    request.SortOrder ?? Descending),
                new AuditEntryFilter(request.AdminId, request.UserId, request.ResourceId));

            return await sender.Send(query, cancellationToken);
        })
        .RequireAuthorization(Policies.Admin)
        .Produces<PagedList<AuditEntryResponse>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status500InternalServerError)
        .WithTags(Tags.Admin);
    }
}
