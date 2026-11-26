namespace Visanion.Modules.Catalog.Application.PromptVersions.GetPromptVersions;

using System.Data.Common;
using Dapper;
using Visanion.Common.Application.Paging;

internal static class PromptVersionList
{
    private const string WhereSql =
        """
        WHERE (@Purpose IS NULL OR p.purpose = @Purpose)
          AND (@VisaTypeId IS NULL OR p.visa_type_id = @VisaTypeId)
          AND (@Status IS NULL OR p.status = @Status)
        """;

    private const string CountSql = $"SELECT COUNT(*) FROM catalog.prompt_versions p {WhereSql}";

    public static async Task<PagedList<PromptVersionSummaryResponse>> ReadAsync(
        DbConnection connection,
        PagingRequest<PromptVersionSummaryResponse> paging,
        PromptVersionFilter filter,
        CancellationToken cancellationToken)
    {
        var parameters = new
        {
            Purpose = (int?)filter.Purpose,
            filter.VisaTypeId,
            Status = (int?)filter.Status,
            Offset = paging.First,
            PageSize = paging.Rows
        };

        var items = (await connection.QueryAsync<PromptVersionSummaryResponse>(
            new CommandDefinition(DataSql(paging), parameters, cancellationToken: cancellationToken))).AsList();

        var totalCount = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(CountSql, parameters, cancellationToken: cancellationToken));

        return new PagedList<PromptVersionSummaryResponse>(items, totalCount);
    }

    private static string DataSql(PagingRequest<PromptVersionSummaryResponse> paging) =>
        $"""
        SELECT
            p.id AS {nameof(PromptVersionSummaryResponse.Id)},
            p.purpose AS {nameof(PromptVersionSummaryResponse.Purpose)},
            p.visa_type_id AS {nameof(PromptVersionSummaryResponse.VisaTypeId)},
            p.version AS {nameof(PromptVersionSummaryResponse.Version)},
            p.status AS {nameof(PromptVersionSummaryResponse.Status)},
            p.description AS {nameof(PromptVersionSummaryResponse.Description)},
            p.created_on_utc AS {nameof(PromptVersionSummaryResponse.CreatedOnUtc)},
            p.activated_on_utc AS {nameof(PromptVersionSummaryResponse.ActivatedOnUtc)}
        FROM catalog.prompt_versions p
        {WhereSql}
        ORDER BY p.{paging.SortBy} {paging.SortDirection}, p.id
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
        """;
}
