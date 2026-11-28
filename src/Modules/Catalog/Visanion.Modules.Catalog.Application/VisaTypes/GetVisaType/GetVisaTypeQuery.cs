namespace Visanion.Modules.Catalog.Application.VisaTypes.GetVisaType;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record GetVisaTypeQuery(Guid Id) : IQuery<VisaTypeDetailsResponse>;

internal sealed class GetVisaTypeQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetVisaTypeQuery, VisaTypeDetailsResponse>
{
    private const string VisaTypeSql =
        $"""
        SELECT
            v.id AS {nameof(VisaTypeRow.Id)},
            v.country_id AS {nameof(VisaTypeRow.CountryId)},
            v.code AS {nameof(VisaTypeRow.Code)},
            v.is_active AS {nameof(VisaTypeRow.IsActive)},
            v.required_document_kinds AS {nameof(VisaTypeRow.RequiredDocumentKinds)},
            v.created_on_utc AS {nameof(VisaTypeRow.CreatedOnUtc)},
            v.updated_on_utc AS {nameof(VisaTypeRow.UpdatedOnUtc)}
        FROM catalog.visa_types v
        WHERE v.id = @Id
        """;

    private const string NamesSql =
        """
        SELECT t.locale, t.name
        FROM catalog.visa_type_translations t
        WHERE t.visa_type_id = @OwnerId
        """;

    public async Task<Result<VisaTypeDetailsResponse>> Handle(GetVisaTypeQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var visaType = await connection.QuerySingleOrDefaultAsync<VisaTypeRow>(
            new CommandDefinition(VisaTypeSql, new { request.Id }, cancellationToken: cancellationToken));

        if (visaType is null)
        {
            return Result.Failure<VisaTypeDetailsResponse>(VisaTypeErrors.NotFound);
        }

        return ToResponse(visaType) with
        {
            Names = await TranslationReader.ReadAsync(connection, NamesSql, visaType.Id, cancellationToken)
        };
    }

    private static VisaTypeDetailsResponse ToResponse(VisaTypeRow row) =>
        new(
            row.Id,
            row.CountryId,
            row.Code,
            row.IsActive,
            RequiredDocumentKindNames.Parse(row.RequiredDocumentKinds),
            row.CreatedOnUtc,
            row.UpdatedOnUtc);

    private sealed class VisaTypeRow
    {
        public Guid Id { get; init; }
        public Guid CountryId { get; init; }
        public string Code { get; init; } = string.Empty;
        public bool IsActive { get; init; }
        public string[] RequiredDocumentKinds { get; init; } = [];
        public DateTime CreatedOnUtc { get; init; }
        public DateTime UpdatedOnUtc { get; init; }
    }
}
