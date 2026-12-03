namespace Visanion.Modules.Billing.Application.Allowances.GetFeedbackDiscussionAllowance;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.UsageLimits;

public sealed record GetFeedbackDiscussionAllowanceQuery(Guid UserId, Guid InterviewId)
    : IQuery<FeedbackDiscussionAllowanceResponse>;

internal sealed class GetFeedbackDiscussionAllowanceQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetFeedbackDiscussionAllowanceQuery, FeedbackDiscussionAllowanceResponse>
{
    private const string Sql =
        $"""
        SELECT
            c.kind AS {nameof(InterviewChargeTerms.Kind)},
            e.feedback_discussions_per_interview AS {nameof(InterviewChargeTerms.FeedbackDiscussionsPerInterview)},
            e.feedback_discussion_minutes AS {nameof(InterviewChargeTerms.FeedbackDiscussionMinutes)}
        FROM billing.interview_charges c
        LEFT JOIN billing.entitlements e ON e.id = c.entitlement_id
        WHERE c.interview_id = @InterviewId
          AND c.user_id = @UserId
        """;

    public async Task<Result<FeedbackDiscussionAllowanceResponse>> Handle(
        GetFeedbackDiscussionAllowanceQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var charge = await connection.QuerySingleOrDefaultAsync<InterviewChargeTerms>(
            new CommandDefinition(Sql, new { request.InterviewId, request.UserId }, cancellationToken: cancellationToken));

        if (charge is null)
        {
            return FeedbackDiscussionAllowanceResponse.None;
        }

        var limits = await UsageLimitReader.ReadAsync(connection, cancellationToken);

        return charge.ToAllowance(limits);
    }
}
