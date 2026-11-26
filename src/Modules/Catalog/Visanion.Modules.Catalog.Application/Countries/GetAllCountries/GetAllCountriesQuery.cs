namespace Visanion.Modules.Catalog.Application.Countries.GetAllCountries;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetAllCountriesQuery : IQuery<IReadOnlyList<CountrySummaryResponse>>;

internal sealed class GetAllCountriesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetAllCountriesQuery, IReadOnlyList<CountrySummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
            c.id AS {nameof(CountrySummaryResponse.Id)},
            c.code AS {nameof(CountrySummaryResponse.Code)},
            d.name AS {nameof(CountrySummaryResponse.Name)},
            c.is_active AS {nameof(CountrySummaryResponse.IsActive)},
            c.updated_on_utc AS {nameof(CountrySummaryResponse.UpdatedOnUtc)}
        FROM catalog.countries c
        JOIN catalog.country_translations d ON d.country_id = c.id AND d.locale = @DefaultLocale
        ORDER BY c.code
        """;

    public async Task<Result<IReadOnlyList<CountrySummaryResponse>>> Handle(
        GetAllCountriesQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var countries = await connection.QueryAsync<CountrySummaryResponse>(
            new CommandDefinition(Sql, new { DefaultLocale = Locales.Default }, cancellationToken: cancellationToken));

        return countries.AsList();
    }
}
