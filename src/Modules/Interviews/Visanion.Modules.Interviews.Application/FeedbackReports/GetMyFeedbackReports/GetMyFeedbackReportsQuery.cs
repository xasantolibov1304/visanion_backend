namespace Visanion.Modules.Interviews.Application.FeedbackReports.GetMyFeedbackReports;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;

public sealed record GetMyFeedbackReportsQuery(Guid InterviewId) : IQuery<IReadOnlyList<MyFeedbackReportSummaryResponse>>;

internal sealed class GetMyFeedbackReportsQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyFeedbackReportsQuery, IReadOnlyList<MyFeedbackReportSummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
            f.id AS {nameof(MyFeedbackReportSummaryResponse.Id)},
            f.status AS {nameof(MyFeedbackReportSummaryResponse.Status)},
            f.overall_score AS {nameof(MyFeedbackReportSummaryResponse.OverallScore)},
            f.risk_level AS {nameof(MyFeedbackReportSummaryResponse.RiskLevel)},
            f.requested_on_utc AS {nameof(MyFeedbackReportSummaryResponse.RequestedOnUtc)},
            f.completed_on_utc AS {nameof(MyFeedbackReportSummaryResponse.CompletedOnUtc)}
        FROM interviews.feedback_reports f
        WHERE f.interview_id = @InterviewId
          AND f.user_id = @UserId
        ORDER BY f.requested_on_utc DESC
        """;

    public async Task<Result<IReadOnlyList<MyFeedbackReportSummaryResponse>>> Handle(
        GetMyFeedbackReportsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var reports = await connection.QueryAsync<MyFeedbackReportSummaryResponse>(
            new CommandDefinition(Sql, new { request.InterviewId, currentUser.UserId }, cancellationToken: cancellationToken));

        return reports.AsList();
    }
}
