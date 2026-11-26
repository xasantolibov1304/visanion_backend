namespace Visanion.Modules.Catalog.Application.VisaTypes.GetVisaTypes;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Domain.Countries;

public sealed record GetVisaTypesQuery(string CountryCode, string Locale) : IQuery<IReadOnlyList<VisaTypeResponse>>;

internal sealed class GetVisaTypesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetVisaTypesQuery, IReadOnlyList<VisaTypeResponse>>
{
    private const string CountrySql =
        """
        SELECT c.id
        FROM catalog.countries c
        WHERE c.code = @CountryCode
          AND c.is_active
        """;

    private const string VisaTypesSql =
        $"""
        SELECT
            v.id AS {nameof(VisaTypeResponse.Id)},
            v.code AS {nameof(VisaTypeResponse.Code)},
            COALESCE(t.name, d.name) AS {nameof(VisaTypeResponse.Name)}
        FROM catalog.visa_types v
        JOIN catalog.visa_type_translations d ON d.visa_type_id = v.id AND d.locale = @DefaultLocale
        LEFT JOIN catalog.visa_type_translations t ON t.visa_type_id = v.id AND t.locale = @Locale
        WHERE v.country_id = @CountryId
          AND v.is_active
        ORDER BY v.code
        """;

    public async Task<Result<IReadOnlyList<VisaTypeResponse>>> Handle(GetVisaTypesQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var countryId = await connection.QuerySingleOrDefaultAsync<Guid?>(
            new CommandDefinition(CountrySql, new { request.CountryCode }, cancellationToken: cancellationToken));

        if (countryId is null)
        {
            return Result.Failure<IReadOnlyList<VisaTypeResponse>>(CountryErrors.NotFound);
        }

        var visaTypes = await connection.QueryAsync<VisaTypeResponse>(
            new CommandDefinition(
                VisaTypesSql,
                new { CountryId = countryId, request.Locale, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        return visaTypes.AsList();
    }
}
