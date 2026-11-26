namespace Visanion.Modules.Catalog.Application.VisaTypes.GetVisaType;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record GetVisaTypeQuery(Guid Id) : IQuery<VisaTypeDetailsResponse>;

internal sealed class GetVisaTypeQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetVisaTypeQuery, VisaTypeDetailsResponse>
{
    private const string VisaTypeSql =
        $"""
        SELECT
            v.id AS {nameof(VisaTypeDetailsResponse.Id)},
            v.country_id AS {nameof(VisaTypeDetailsResponse.CountryId)},
            v.code AS {nameof(VisaTypeDetailsResponse.Code)},
            v.is_active AS {nameof(VisaTypeDetailsResponse.IsActive)},
            v.created_on_utc AS {nameof(VisaTypeDetailsResponse.CreatedOnUtc)},
            v.updated_on_utc AS {nameof(VisaTypeDetailsResponse.UpdatedOnUtc)}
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

        var visaType = await connection.QuerySingleOrDefaultAsync<VisaTypeDetailsResponse>(
            new CommandDefinition(VisaTypeSql, new { request.Id }, cancellationToken: cancellationToken));

        if (visaType is null)
        {
            return Result.Failure<VisaTypeDetailsResponse>(VisaTypeErrors.NotFound);
        }

        return visaType with { Names = await TranslationReader.ReadAsync(connection, NamesSql, visaType.Id, cancellationToken) };
    }
}
