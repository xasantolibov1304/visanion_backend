namespace Visanion.Modules.Billing.Application.UsageLimits;

using System.Data.Common;
using Dapper;
using Visanion.Modules.Billing.Domain.UsageLimits;

internal static class UsageLimitReader
{
    private const string Sql =
        $"""
        SELECT
            l.trial_interviews AS {nameof(UsageLimitsResponse.TrialInterviews)},
            l.trial_document_uploads AS {nameof(UsageLimitsResponse.TrialDocumentUploads)},
            l.trial_document_checks AS {nameof(UsageLimitsResponse.TrialDocumentChecks)},
            l.document_uploads_per_day AS {nameof(UsageLimitsResponse.DocumentUploadsPerDay)},
            l.document_checks_per_day AS {nameof(UsageLimitsResponse.DocumentChecksPerDay)},
            l.trial_feedback_discussions_per_interview AS {nameof(UsageLimitsResponse.TrialFeedbackDiscussionsPerInterview)},
            l.trial_feedback_discussion_minutes AS {nameof(UsageLimitsResponse.TrialFeedbackDiscussionMinutes)},
            l.updated_on_utc AS {nameof(UsageLimitsResponse.UpdatedOnUtc)}
        FROM billing.usage_limits l
        WHERE l.id = @Id
        """;

    internal static async Task<UsageLimitsResponse> ReadAsync(DbConnection connection, CancellationToken cancellationToken) =>
        await connection.QuerySingleAsync<UsageLimitsResponse>(
            new CommandDefinition(Sql, new { Id = UsageLimit.CurrentId }, cancellationToken: cancellationToken));
}
