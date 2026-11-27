namespace Visanion.Modules.Billing.Application.Allowances;

using System.Data.Common;
using Dapper;
using Visanion.Modules.Billing.Domain.InterviewCharges;
using Visanion.Modules.Billing.Domain.Packages;

internal static class AllowanceReader
{
    private const string Sql =
        $"""
        SELECT
            COALESCE((
                SELECT a.trial_interviews_used
                FROM billing.billing_accounts a
                WHERE a.user_id = @UserId), 0) AS {nameof(AllowanceRow.TrialInterviewsUsed)},
            COALESCE((
                SELECT SUM(e.credits_total - e.credits_used)
                FROM billing.entitlements e
                WHERE e.user_id = @UserId
                  AND e.kind = @Credits
                  AND e.expires_on_utc > @Now), 0) AS {nameof(AllowanceRow.CreditsLeft)},
            (
                SELECT MAX(e.daily_interview_limit)
                FROM billing.entitlements e
                WHERE e.user_id = @UserId
                  AND e.kind = @TimePass
                  AND e.expires_on_utc > @Now) AS {nameof(AllowanceRow.PassDailyLimit)},
            (
                SELECT MAX(e.expires_on_utc)
                FROM billing.entitlements e
                WHERE e.user_id = @UserId
                  AND e.kind = @TimePass
                  AND e.expires_on_utc > @Now) AS {nameof(AllowanceRow.PassExpiresOnUtc)},
            (
                SELECT COUNT(*)
                FROM billing.interview_charges c
                WHERE c.user_id = @UserId
                  AND c.kind = @TimePassCharge
                  AND c.charged_on_utc >= @StartOfTodayUtc) AS {nameof(AllowanceRow.PassUsedToday)}
        """;

    internal static async Task<AllowanceRow> ReadAsync(
        DbConnection connection,
        Guid userId,
        DateTime utcNow,
        DateTime startOfTodayUtc,
        CancellationToken cancellationToken) =>
        await connection.QuerySingleAsync<AllowanceRow>(
            new CommandDefinition(
                Sql,
                new
                {
                    UserId = userId,
                    Now = utcNow,
                    StartOfTodayUtc = startOfTodayUtc,
                    Credits = (int)PackageKind.Credits,
                    TimePass = (int)PackageKind.TimePass,
                    TimePassCharge = (int)ChargeKind.TimePass
                },
                cancellationToken: cancellationToken));
}

internal sealed class AllowanceRow
{
    public int TrialInterviewsUsed { get; init; }
    public long CreditsLeft { get; init; }
    public int? PassDailyLimit { get; init; }
    public DateTime? PassExpiresOnUtc { get; init; }
    public long PassUsedToday { get; init; }

    public InterviewAllowanceResponse ToResponse(int trialInterviews)
    {
        var passUsedToday = (int)PassUsedToday;

        if (PassDailyLimit is { } dailyLimit)
        {
            var passLeft = Math.Max(dailyLimit - passUsedToday, 0);

            return new InterviewAllowanceResponse(passLeft > 0, passLeft, 0, (int)CreditsLeft, dailyLimit, passUsedToday, PassExpiresOnUtc);
        }

        var trialLeft = Math.Max(trialInterviews - TrialInterviewsUsed, 0);
        var remaining = trialLeft + (int)CreditsLeft;

        return new InterviewAllowanceResponse(remaining > 0, remaining, trialLeft, (int)CreditsLeft, null, 0, null);
    }
}
