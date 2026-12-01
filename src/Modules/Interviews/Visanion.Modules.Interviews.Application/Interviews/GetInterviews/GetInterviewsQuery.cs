namespace Visanion.Modules.Interviews.Application.Interviews.GetInterviews;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Application.Paging;

public sealed record GetInterviewsQuery(
    PagingRequest<AdminInterviewSummaryResponse> Paging,
    AdminInterviewFilter? Filter = null) : IPagedListQuery<AdminInterviewSummaryResponse>;

internal sealed class GetInterviewsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IPagedListQueryHandler<GetInterviewsQuery, AdminInterviewSummaryResponse>
{
    private const string WhereSql =
        """
        WHERE (@UserId::uuid IS NULL OR i.user_id = @UserId)
          AND (@VisaTypeCode::text IS NULL OR i.visa_type_code = @VisaTypeCode)
          AND (@Status::integer IS NULL OR i.status = @Status)
        """;

    private const string CountSql = $"SELECT COUNT(*) FROM interviews.interviews i {WhereSql}";

    public async Task<PagedList<AdminInterviewSummaryResponse>> Handle(GetInterviewsQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter ?? AdminInterviewFilter.None;

        var parameters = new
        {
            filter.UserId,
            filter.VisaTypeCode,
            Status = (int?)filter.Status,
            Offset = request.Paging.First,
            PageSize = request.Paging.Rows
        };

        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var items = (await connection.QueryAsync<AdminInterviewSummaryResponse>(
            new CommandDefinition(DataSql(request.Paging), parameters, cancellationToken: cancellationToken))).AsList();

        var totalCount = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(CountSql, parameters, cancellationToken: cancellationToken));

        return new PagedList<AdminInterviewSummaryResponse>(items, totalCount);
    }

    private static string DataSql(PagingRequest<AdminInterviewSummaryResponse> paging) =>
        $"""
        SELECT
            i.id AS {nameof(AdminInterviewSummaryResponse.Id)},
            i.user_id AS {nameof(AdminInterviewSummaryResponse.UserId)},
            i.country_code AS {nameof(AdminInterviewSummaryResponse.CountryCode)},
            i.visa_type_code AS {nameof(AdminInterviewSummaryResponse.VisaTypeCode)},
            i.language AS {nameof(AdminInterviewSummaryResponse.Language)},
            i.interviewer AS {nameof(AdminInterviewSummaryResponse.Interviewer)},
            i.mode AS {nameof(AdminInterviewSummaryResponse.Mode)},
            i.status AS {nameof(AdminInterviewSummaryResponse.Status)},
            i.terminated_for AS {nameof(AdminInterviewSummaryResponse.TerminatedFor)},
            i.started_on_utc AS {nameof(AdminInterviewSummaryResponse.StartedOnUtc)},
            i.finished_on_utc AS {nameof(AdminInterviewSummaryResponse.FinishedOnUtc)}
        FROM interviews.interviews i
        {WhereSql}
        ORDER BY i.{paging.SortBy} {paging.SortDirection}, i.id
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
        """;
}
