namespace Visanion.Modules.Interviews.Application.FeedbackReports.GetFeedbackReports;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetFeedbackReportsQuery(Guid InterviewId) : IQuery<IReadOnlyList<FeedbackReportSummaryResponse>>;

internal sealed class GetFeedbackReportsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetFeedbackReportsQuery, IReadOnlyList<FeedbackReportSummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
            f.id AS {nameof(FeedbackReportSummaryResponse.Id)},
            f.status AS {nameof(FeedbackReportSummaryResponse.Status)},
            f.prompt_version_id AS {nameof(FeedbackReportSummaryResponse.PromptVersionId)},
            f.requested_by_user_id AS {nameof(FeedbackReportSummaryResponse.RequestedByUserId)},
            f.failure_code AS {nameof(FeedbackReportSummaryResponse.FailureCode)},
            f.attempt_count AS {nameof(FeedbackReportSummaryResponse.AttemptCount)},
            f.requested_on_utc AS {nameof(FeedbackReportSummaryResponse.RequestedOnUtc)},
            f.completed_on_utc AS {nameof(FeedbackReportSummaryResponse.CompletedOnUtc)}
        FROM interviews.feedback_reports f
        WHERE f.interview_id = @InterviewId
        ORDER BY f.requested_on_utc DESC
        """;

    public async Task<Result<IReadOnlyList<FeedbackReportSummaryResponse>>> Handle(
        GetFeedbackReportsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var reports = await connection.QueryAsync<FeedbackReportSummaryResponse>(
            new CommandDefinition(Sql, new { request.InterviewId }, cancellationToken: cancellationToken));

        return reports.AsList();
    }
}
