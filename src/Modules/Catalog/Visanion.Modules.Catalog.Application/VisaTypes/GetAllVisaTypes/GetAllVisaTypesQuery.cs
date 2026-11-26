namespace Visanion.Modules.Catalog.Application.VisaTypes.GetAllVisaTypes;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetAllVisaTypesQuery(Guid? CountryId = null) : IQuery<IReadOnlyList<VisaTypeSummaryResponse>>;

internal sealed class GetAllVisaTypesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetAllVisaTypesQuery, IReadOnlyList<VisaTypeSummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
            v.id AS {nameof(VisaTypeSummaryResponse.Id)},
            v.country_id AS {nameof(VisaTypeSummaryResponse.CountryId)},
            c.code AS {nameof(VisaTypeSummaryResponse.CountryCode)},
            v.code AS {nameof(VisaTypeSummaryResponse.Code)},
            d.name AS {nameof(VisaTypeSummaryResponse.Name)},
            v.is_active AS {nameof(VisaTypeSummaryResponse.IsActive)},
            v.updated_on_utc AS {nameof(VisaTypeSummaryResponse.UpdatedOnUtc)}
        FROM catalog.visa_types v
        JOIN catalog.countries c ON c.id = v.country_id
        JOIN catalog.visa_type_translations d ON d.visa_type_id = v.id AND d.locale = @DefaultLocale
        WHERE @CountryId IS NULL OR v.country_id = @CountryId
        ORDER BY c.code, v.code
        """;

    public async Task<Result<IReadOnlyList<VisaTypeSummaryResponse>>> Handle(
        GetAllVisaTypesQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var visaTypes = await connection.QueryAsync<VisaTypeSummaryResponse>(
            new CommandDefinition(
                Sql,
                new { request.CountryId, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        return visaTypes.AsList();
    }
}
