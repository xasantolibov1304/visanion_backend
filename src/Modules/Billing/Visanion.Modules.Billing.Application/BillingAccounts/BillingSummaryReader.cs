namespace Visanion.Modules.Billing.Application.BillingAccounts;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Modules.Billing.Application.Allowances;
using Visanion.Modules.Billing.Application.UsageLimits;

internal static class BillingSummaryReader
{
    private const string EntitlementsSql =
        $"""
        SELECT
            e.id AS {nameof(EntitlementResponse.Id)},
            e.package_id AS {nameof(EntitlementResponse.PackageId)},
            COALESCE(t.name, d.name, p.code) AS {nameof(EntitlementResponse.PackageName)},
            e.kind AS {nameof(EntitlementResponse.Kind)},
            e.source AS {nameof(EntitlementResponse.Source)},
            e.credits_total AS {nameof(EntitlementResponse.CreditsTotal)},
            e.credits_used AS {nameof(EntitlementResponse.CreditsUsed)},
            e.daily_interview_limit AS {nameof(EntitlementResponse.DailyInterviewLimit)},
            e.granted_on_utc AS {nameof(EntitlementResponse.GrantedOnUtc)},
            e.expires_on_utc AS {nameof(EntitlementResponse.ExpiresOnUtc)},
            e.expires_on_utc > @Now AS {nameof(EntitlementResponse.IsActive)}
        FROM billing.entitlements e
        JOIN billing.packages p ON p.id = e.package_id
        LEFT JOIN billing.package_translations d ON d.package_id = p.id AND d.locale = @DefaultLocale
        LEFT JOIN billing.package_translations t ON t.package_id = p.id AND t.locale = @Locale
        WHERE e.user_id = @UserId
        ORDER BY e.granted_on_utc DESC
        """;

    internal static async Task<BillingSummaryResponse> ReadAsync(
        IDbConnectionFactory dbConnectionFactory,
        BillingSummaryRequest request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var allowance = await AllowanceReader.ReadAsync(
            connection,
            request.UserId,
            request.UtcNow,
            request.StartOfTodayUtc,
            cancellationToken);

        var entitlements = await connection.QueryAsync<EntitlementResponse>(
            new CommandDefinition(
                EntitlementsSql,
                new { request.UserId, Now = request.UtcNow, request.Locale, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        var limits = await UsageLimitReader.ReadAsync(connection, cancellationToken);

        return new BillingSummaryResponse(allowance.ToResponse(limits.TrialInterviews), entitlements.AsList());
    }
}

internal sealed record BillingSummaryRequest(
    Guid UserId,
    string Locale,
    DateTime UtcNow,
    DateTime StartOfTodayUtc);
