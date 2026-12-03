namespace Visanion.Modules.Billing.Application.Packages.GetPackages;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetPackagesQuery(string Locale) : IQuery<IReadOnlyList<PackageResponse>>;

internal sealed class GetPackagesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetPackagesQuery, IReadOnlyList<PackageResponse>>
{
    private const string Sql =
        $"""
        SELECT
            p.id AS {nameof(PackageResponse.Id)},
            p.code AS {nameof(PackageResponse.Code)},
            p.kind AS {nameof(PackageResponse.Kind)},
            COALESCE(t.name, d.name) AS {nameof(PackageResponse.Name)},
            p.price_amount AS {nameof(PackageResponse.PriceAmount)},
            p.currency AS {nameof(PackageResponse.Currency)},
            p.interview_credits AS {nameof(PackageResponse.InterviewCredits)},
            p.daily_interview_limit AS {nameof(PackageResponse.DailyInterviewLimit)},
            p.feedback_discussions_per_interview AS {nameof(PackageResponse.FeedbackDiscussionsPerInterview)},
            p.feedback_discussion_minutes AS {nameof(PackageResponse.FeedbackDiscussionMinutes)},
            p.validity_days AS {nameof(PackageResponse.ValidityDays)}
        FROM billing.packages p
        JOIN billing.package_translations d ON d.package_id = p.id AND d.locale = @DefaultLocale
        LEFT JOIN billing.package_translations t ON t.package_id = p.id AND t.locale = @Locale
        WHERE p.is_active
        ORDER BY p.sort_order, p.code
        """;

    public async Task<Result<IReadOnlyList<PackageResponse>>> Handle(GetPackagesQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var packages = await connection.QueryAsync<PackageResponse>(
            new CommandDefinition(
                Sql,
                new { request.Locale, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        return packages.AsList();
    }
}
