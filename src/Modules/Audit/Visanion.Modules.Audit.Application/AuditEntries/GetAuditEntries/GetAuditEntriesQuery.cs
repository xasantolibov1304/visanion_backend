namespace Visanion.Modules.Audit.Application.AuditEntries.GetAuditEntries;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Application.Paging;

public sealed record GetAuditEntriesQuery(
    PagingRequest<AuditEntryResponse> Paging,
    AuditEntryFilter? Filter = null) : IPagedListQuery<AuditEntryResponse>;

internal sealed class GetAuditEntriesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IPagedListQueryHandler<GetAuditEntriesQuery, AuditEntryResponse>
{
    private const string WhereSql =
        """
        WHERE (@AdminId::uuid IS NULL OR e.admin_id = @AdminId)
          AND (@UserId::uuid IS NULL OR e.user_id = @UserId)
          AND (@ResourceId::uuid IS NULL OR e.resource_id = @ResourceId)
        """;

    private const string CountSql = $"SELECT COUNT(*) FROM audit.audit_entries e {WhereSql}";

    public async Task<PagedList<AuditEntryResponse>> Handle(GetAuditEntriesQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter ?? AuditEntryFilter.None;

        var parameters = new
        {
            filter.AdminId,
            filter.UserId,
            filter.ResourceId,
            Offset = request.Paging.First,
            PageSize = request.Paging.Rows
        };

        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var items = (await connection.QueryAsync<AuditEntryResponse>(
            new CommandDefinition(DataSql(request.Paging), parameters, cancellationToken: cancellationToken))).AsList();

        var totalCount = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(CountSql, parameters, cancellationToken: cancellationToken));

        return new PagedList<AuditEntryResponse>(items, totalCount);
    }

    private static string DataSql(PagingRequest<AuditEntryResponse> paging) =>
        $"""
        SELECT
            e.id AS {nameof(AuditEntryResponse.Id)},
            e.admin_id AS {nameof(AuditEntryResponse.AdminId)},
            e.user_id AS {nameof(AuditEntryResponse.UserId)},
            e.source_module AS {nameof(AuditEntryResponse.SourceModule)},
            e.resource AS {nameof(AuditEntryResponse.Resource)},
            e.resource_id AS {nameof(AuditEntryResponse.ResourceId)},
            e.occurred_on_utc AS {nameof(AuditEntryResponse.OccurredOnUtc)}
        FROM audit.audit_entries e
        {WhereSql}
        ORDER BY e.{paging.SortBy} {paging.SortDirection}, e.id
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
        """;
}
