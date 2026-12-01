namespace Visanion.Modules.Interviews.Application.Interviews.GetMyInterviews;

using System.Data.Common;
using Dapper;
using Visanion.Common.Application.Paging;

internal static class InterviewList
{
    private const string WhereSql =
        """
        WHERE i.user_id = @UserId
          AND (@VisaTypeCode::text IS NULL OR i.visa_type_code = @VisaTypeCode)
          AND (@Status::integer IS NULL OR i.status = @Status)
        """;

    private const string CountSql = $"SELECT COUNT(*) FROM interviews.interviews i {WhereSql}";

    public static async Task<PagedList<InterviewSummaryResponse>> ReadAsync(
        DbConnection connection,
        Guid userId,
        PagingRequest<InterviewSummaryResponse> paging,
        InterviewFilter filter,
        CancellationToken cancellationToken)
    {
        var parameters = new
        {
            UserId = userId,
            filter.VisaTypeCode,
            Status = (int?)filter.Status,
            Offset = paging.First,
            PageSize = paging.Rows
        };

        var items = (await connection.QueryAsync<InterviewSummaryResponse>(
            new CommandDefinition(DataSql(paging), parameters, cancellationToken: cancellationToken))).AsList();

        var totalCount = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(CountSql, parameters, cancellationToken: cancellationToken));

        return new PagedList<InterviewSummaryResponse>(items, totalCount);
    }

    private static string DataSql(PagingRequest<InterviewSummaryResponse> paging) =>
        $"""
        SELECT
            i.id AS {nameof(InterviewSummaryResponse.Id)},
            i.country_code AS {nameof(InterviewSummaryResponse.CountryCode)},
            i.visa_type_code AS {nameof(InterviewSummaryResponse.VisaTypeCode)},
            i.language AS {nameof(InterviewSummaryResponse.Language)},
            i.difficulty AS {nameof(InterviewSummaryResponse.Difficulty)},
            i.interviewer AS {nameof(InterviewSummaryResponse.Interviewer)},
            i.status AS {nameof(InterviewSummaryResponse.Status)},
            i.terminated_for AS {nameof(InterviewSummaryResponse.TerminatedFor)},
            i.min_turns AS {nameof(InterviewSummaryResponse.MinTurns)},
            i.max_turns AS {nameof(InterviewSummaryResponse.MaxTurns)},
            i.started_on_utc AS {nameof(InterviewSummaryResponse.StartedOnUtc)},
            i.finished_on_utc AS {nameof(InterviewSummaryResponse.FinishedOnUtc)}
        FROM interviews.interviews i
        {WhereSql}
        ORDER BY i.{paging.SortBy} {paging.SortDirection}, i.id
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
        """;
}
