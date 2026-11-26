namespace Visanion.Modules.Catalog.Application.Countries.GetCountries;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetCountriesQuery(string Locale) : IQuery<IReadOnlyList<CountryResponse>>;

internal sealed class GetCountriesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetCountriesQuery, IReadOnlyList<CountryResponse>>
{
    private const string Sql =
        $"""
        SELECT
            c.code AS {nameof(CountryResponse.Code)},
            COALESCE(t.name, d.name) AS {nameof(CountryResponse.Name)}
        FROM catalog.countries c
        JOIN catalog.country_translations d ON d.country_id = c.id AND d.locale = @DefaultLocale
        LEFT JOIN catalog.country_translations t ON t.country_id = c.id AND t.locale = @Locale
        WHERE c.is_active
        ORDER BY COALESCE(t.name, d.name)
        """;

    public async Task<Result<IReadOnlyList<CountryResponse>>> Handle(GetCountriesQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var countries = await connection.QueryAsync<CountryResponse>(
            new CommandDefinition(
                Sql,
                new { request.Locale, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        return countries.AsList();
    }
}
