namespace Visanion.Modules.Catalog.Application.VisaTypes.GetVisaTypes;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Domain.Countries;
using Visanion.Modules.Catalog.Domain.DocumentTypes;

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

    private const string RequiredDocumentsSql =
        $"""
        SELECT
            v.id AS {nameof(RequiredDocumentRow.VisaTypeId)},
            dt.code AS {nameof(RequiredDocumentRow.Code)},
            COALESCE(n.name, d.name) AS {nameof(RequiredDocumentRow.Name)},
            dt.category AS {nameof(RequiredDocumentRow.Category)},
            dt.allows_multiple_files AS {nameof(RequiredDocumentRow.AllowsMultipleFiles)}
        FROM catalog.visa_types v
        CROSS JOIN LATERAL unnest(v.required_document_types) AS r(code)
        JOIN catalog.document_types dt ON dt.code = r.code
        JOIN catalog.document_type_translations d ON d.document_type_id = dt.id AND d.locale = @DefaultLocale
        LEFT JOIN catalog.document_type_translations n ON n.document_type_id = dt.id AND n.locale = @Locale
        WHERE v.id = ANY(@VisaTypeIds)
        ORDER BY dt.category, dt.sort_order, dt.code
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

        var visaTypes = (await connection.QueryAsync<VisaTypeResponse>(
            new CommandDefinition(
                VisaTypesSql,
                new { CountryId = countryId, request.Locale, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken))).AsList();

        var documents = (await connection.QueryAsync<RequiredDocumentRow>(
            new CommandDefinition(
                RequiredDocumentsSql,
                new
                {
                    VisaTypeIds = visaTypes.Select(visaType => visaType.Id).ToArray(),
                    request.Locale,
                    DefaultLocale = Locales.Default
                },
                cancellationToken: cancellationToken))).ToLookup(row => row.VisaTypeId);

        return visaTypes
            .Select(visaType => visaType with
            {
                RequiredDocuments = [.. documents[visaType.Id].Select(row => row.ToResponse())]
            })
            .ToList();
    }

    private sealed class RequiredDocumentRow
    {
        public Guid VisaTypeId { get; init; }
        public string Code { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public DocumentCategory Category { get; init; }
        public bool AllowsMultipleFiles { get; init; }

        public RequiredDocumentResponse ToResponse() => new(Code, Name, Category, AllowsMultipleFiles);
    }
}
