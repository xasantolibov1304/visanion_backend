namespace Visanion.Modules.Catalog.Application.PromptVersions.GetPromptVersions;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Application.Paging;

public sealed record GetPromptVersionsQuery(
    PagingRequest<PromptVersionSummaryResponse> Paging,
    PromptVersionFilter? Filter = null) : IPagedListQuery<PromptVersionSummaryResponse>;

internal sealed class GetPromptVersionsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IPagedListQueryHandler<GetPromptVersionsQuery, PromptVersionSummaryResponse>
{
    public async Task<PagedList<PromptVersionSummaryResponse>> Handle(
        GetPromptVersionsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        return await PromptVersionList.ReadAsync(
            connection,
            request.Paging,
            request.Filter ?? PromptVersionFilter.None,
            cancellationToken);
    }
}
