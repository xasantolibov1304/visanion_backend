namespace Visanion.Modules.Billing.Application.Packages.GetAllPackages;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetAllPackagesQuery : IQuery<IReadOnlyList<PackageDetailsResponse>>;

internal sealed class GetAllPackagesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetAllPackagesQuery, IReadOnlyList<PackageDetailsResponse>>
{
    private const string PackagesSql =
        $"""
        SELECT
            p.id AS {nameof(PackageDetailsResponse.Id)},
            p.code AS {nameof(PackageDetailsResponse.Code)},
            p.kind AS {nameof(PackageDetailsResponse.Kind)},
            p.price_amount AS {nameof(PackageDetailsResponse.PriceAmount)},
            p.currency AS {nameof(PackageDetailsResponse.Currency)},
            p.interview_credits AS {nameof(PackageDetailsResponse.InterviewCredits)},
            p.daily_interview_limit AS {nameof(PackageDetailsResponse.DailyInterviewLimit)},
            p.feedback_discussions_per_interview AS {nameof(PackageDetailsResponse.FeedbackDiscussionsPerInterview)},
            p.feedback_discussion_minutes AS {nameof(PackageDetailsResponse.FeedbackDiscussionMinutes)},
            p.validity_days AS {nameof(PackageDetailsResponse.ValidityDays)},
            p.sort_order AS {nameof(PackageDetailsResponse.SortOrder)},
            p.is_active AS {nameof(PackageDetailsResponse.IsActive)},
            p.created_on_utc AS {nameof(PackageDetailsResponse.CreatedOnUtc)},
            p.updated_on_utc AS {nameof(PackageDetailsResponse.UpdatedOnUtc)}
        FROM billing.packages p
        ORDER BY p.sort_order, p.code
        """;

    private const string NamesSql =
        """
        SELECT t.package_id AS PackageId, t.locale AS Locale, t.name AS Name
        FROM billing.package_translations t
        """;

    public async Task<Result<IReadOnlyList<PackageDetailsResponse>>> Handle(
        GetAllPackagesQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var packages = await connection.QueryAsync<PackageDetailsResponse>(
            new CommandDefinition(PackagesSql, cancellationToken: cancellationToken));

        var names = (await connection.QueryAsync<(Guid PackageId, string Locale, string Name)>(
                new CommandDefinition(NamesSql, cancellationToken: cancellationToken)))
            .ToLookup(row => row.PackageId);

        return packages
            .Select(package => package with
            {
                Names = names[package.Id].ToDictionary(row => row.Locale, row => row.Name, StringComparer.Ordinal)
            })
            .ToList();
    }
}
