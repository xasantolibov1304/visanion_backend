namespace Visanion.Modules.Catalog.Application.Questions.GetQuestions;

using System.Data.Common;
using Dapper;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Paging;

internal static class QuestionList
{
    private const string WhereSql =
        """
        WHERE (@VisaTypeId IS NULL OR q.visa_type_id = @VisaTypeId)
          AND (@IsActive IS NULL OR q.is_active = @IsActive)
        """;

    private const string CountSql = $"SELECT COUNT(*) FROM catalog.questions q {WhereSql}";

    public static async Task<PagedList<QuestionSummaryResponse>> ReadAsync(
        DbConnection connection,
        PagingRequest<QuestionSummaryResponse> paging,
        QuestionFilter filter,
        CancellationToken cancellationToken)
    {
        var parameters = new
        {
            filter.VisaTypeId,
            filter.IsActive,
            DefaultLocale = Locales.Default,
            Offset = paging.First,
            PageSize = paging.Rows
        };

        var items = (await connection.QueryAsync<QuestionSummaryResponse>(
            new CommandDefinition(DataSql(paging), parameters, cancellationToken: cancellationToken))).AsList();

        var totalCount = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(CountSql, parameters, cancellationToken: cancellationToken));

        return new PagedList<QuestionSummaryResponse>(items, totalCount);
    }

    private static string DataSql(PagingRequest<QuestionSummaryResponse> paging) =>
        $"""
        SELECT
            s.id AS {nameof(QuestionSummaryResponse.Id)},
            s.visa_type_id AS {nameof(QuestionSummaryResponse.VisaTypeId)},
            s.text AS {nameof(QuestionSummaryResponse.Text)},
            s.sort_order AS {nameof(QuestionSummaryResponse.SortOrder)},
            s.is_active AS {nameof(QuestionSummaryResponse.IsActive)},
            s.updated_on_utc AS {nameof(QuestionSummaryResponse.UpdatedOnUtc)}
        FROM (
            SELECT q.id, q.visa_type_id, d.text, q.sort_order, q.is_active, q.updated_on_utc
            FROM catalog.questions q
            JOIN catalog.question_translations d ON d.question_id = q.id AND d.locale = @DefaultLocale
            {WhereSql}
        ) s
        ORDER BY s.{paging.SortBy} {paging.SortDirection}, s.id
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
        """;
}
