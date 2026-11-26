namespace Visanion.Modules.Catalog.Application.Countries.GetCountry;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.Countries;

public sealed record GetCountryQuery(Guid Id) : IQuery<CountryDetailsResponse>;

internal sealed class GetCountryQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetCountryQuery, CountryDetailsResponse>
{
    private const string CountrySql =
        $"""
        SELECT
            c.id AS {nameof(CountryDetailsResponse.Id)},
            c.code AS {nameof(CountryDetailsResponse.Code)},
            c.is_active AS {nameof(CountryDetailsResponse.IsActive)},
            c.created_on_utc AS {nameof(CountryDetailsResponse.CreatedOnUtc)},
            c.updated_on_utc AS {nameof(CountryDetailsResponse.UpdatedOnUtc)}
        FROM catalog.countries c
        WHERE c.id = @Id
        """;

    private const string NamesSql =
        """
        SELECT t.locale, t.name
        FROM catalog.country_translations t
        WHERE t.country_id = @OwnerId
        """;

    public async Task<Result<CountryDetailsResponse>> Handle(GetCountryQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var country = await connection.QuerySingleOrDefaultAsync<CountryDetailsResponse>(
            new CommandDefinition(CountrySql, new { request.Id }, cancellationToken: cancellationToken));

        if (country is null)
        {
            return Result.Failure<CountryDetailsResponse>(CountryErrors.NotFound);
        }

        return country with { Names = await TranslationReader.ReadAsync(connection, NamesSql, country.Id, cancellationToken) };
    }
}
