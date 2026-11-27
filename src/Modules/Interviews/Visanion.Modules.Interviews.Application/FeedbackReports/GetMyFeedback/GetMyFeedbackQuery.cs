namespace Visanion.Modules.Interviews.Application.FeedbackReports.GetMyFeedback;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Domain.FeedbackReports;

public sealed record GetMyFeedbackQuery(Guid InterviewId, Guid? ReportId = null) : IQuery<FeedbackReportResponse>;

internal sealed class GetMyFeedbackQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyFeedbackQuery, FeedbackReportResponse>
{
    private const string ReportSql =
        $"""
        SELECT
            f.id AS {nameof(FeedbackReportResponse.Id)},
            f.interview_id AS {nameof(FeedbackReportResponse.InterviewId)},
            f.language AS {nameof(FeedbackReportResponse.Language)},
            f.status AS {nameof(FeedbackReportResponse.Status)},
            f.overall_score AS {nameof(FeedbackReportResponse.OverallScore)},
            f.risk_level AS {nameof(FeedbackReportResponse.RiskLevel)},
            f.summary AS {nameof(FeedbackReportResponse.Summary)},
            f.failure_code AS {nameof(FeedbackReportResponse.FailureCode)},
            f.requested_on_utc AS {nameof(FeedbackReportResponse.RequestedOnUtc)},
            f.completed_on_utc AS {nameof(FeedbackReportResponse.CompletedOnUtc)}
        FROM interviews.feedback_reports f
        WHERE f.interview_id = @InterviewId
          AND f.user_id = @UserId
          AND (@ReportId::uuid IS NULL OR f.id = @ReportId)
        ORDER BY f.requested_on_utc DESC
        LIMIT 1
        """;

    private const string CriteriaSql =
        $"""
        SELECT
            c.criterion AS {nameof(FeedbackCriterionResponse.Criterion)},
            c.score AS {nameof(FeedbackCriterionResponse.Score)},
            c.comment AS {nameof(FeedbackCriterionResponse.Comment)}
        FROM interviews.feedback_criteria c
        WHERE c.feedback_report_id = @ReportId
        ORDER BY c.criterion
        """;

    private const string AnswersSql =
        $"""
        SELECT
            a.turn_number AS {nameof(AnswerReviewResponse.TurnNumber)},
            a.assessment AS {nameof(AnswerReviewResponse.Assessment)},
            a.better_answer AS {nameof(AnswerReviewResponse.BetterAnswer)},
            a.is_flagged AS {nameof(AnswerReviewResponse.IsFlagged)}
        FROM interviews.answer_reviews a
        WHERE a.feedback_report_id = @ReportId
        ORDER BY a.turn_number
        """;

    public async Task<Result<FeedbackReportResponse>> Handle(GetMyFeedbackQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var report = await connection.QuerySingleOrDefaultAsync<FeedbackReportResponse>(
            new CommandDefinition(
                ReportSql,
                new { request.InterviewId, request.ReportId, currentUser.UserId },
                cancellationToken: cancellationToken));

        if (report is null)
        {
            return Result.Failure<FeedbackReportResponse>(FeedbackReportErrors.NotFound);
        }

        var parameters = new { ReportId = report.Id };

        var criteria = await connection.QueryAsync<FeedbackCriterionResponse>(
            new CommandDefinition(CriteriaSql, parameters, cancellationToken: cancellationToken));

        var answers = await connection.QueryAsync<AnswerReviewResponse>(
            new CommandDefinition(AnswersSql, parameters, cancellationToken: cancellationToken));

        return report with { Criteria = criteria.AsList(), Answers = answers.AsList() };
    }
}
