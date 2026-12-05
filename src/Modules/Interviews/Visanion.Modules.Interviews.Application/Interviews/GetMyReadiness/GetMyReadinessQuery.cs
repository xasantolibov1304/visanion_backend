namespace Visanion.Modules.Interviews.Application.Interviews.GetMyReadiness;

using Dapper;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Domain.FeedbackReports;

public sealed record GetMyReadinessQuery(string? VisaTypeCode = null) : IQuery<ReadinessResponse>;

internal sealed class GetMyReadinessQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser,
    IOptions<InterviewOptions> options) : IQueryHandler<GetMyReadinessQuery, ReadinessResponse>
{
    private const string Sql =
        """
        SELECT latest.overall_score
        FROM (
            SELECT DISTINCT ON (f.interview_id)
                f.overall_score,
                i.finished_on_utc
            FROM interviews.feedback_reports f
            JOIN interviews.interviews i ON i.id = f.interview_id
            WHERE f.user_id = @UserId
              AND i.user_id = @UserId
              AND f.status = @Ready
              AND f.overall_score IS NOT NULL
              AND (@VisaTypeCode::text IS NULL OR i.visa_type_code = @VisaTypeCode)
            ORDER BY f.interview_id, f.completed_on_utc DESC
        ) latest
        ORDER BY latest.finished_on_utc DESC
        LIMIT @Window
        """;

    public async Task<Result<ReadinessResponse>> Handle(GetMyReadinessQuery request, CancellationToken cancellationToken)
    {
        var readiness = options.Value;

        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var parameters = new
        {
            currentUser.UserId,
            request.VisaTypeCode,
            Ready = (int)FeedbackStatus.Ready,
            Window = readiness.ReadinessWindow
        };

        var scores = await connection.QueryAsync<int>(
            new CommandDefinition(Sql, parameters, cancellationToken: cancellationToken));

        return ReadinessScore.Calculate(scores.AsList(), readiness.ReadinessInterviews);
    }
}
