namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetAllDocumentTypes;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetAllDocumentTypesQuery : IQuery<IReadOnlyList<DocumentTypeSummaryResponse>>;

internal sealed class GetAllDocumentTypesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetAllDocumentTypesQuery, IReadOnlyList<DocumentTypeSummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
            t.id AS {nameof(DocumentTypeSummaryResponse.Id)},
            t.code AS {nameof(DocumentTypeSummaryResponse.Code)},
            d.name AS {nameof(DocumentTypeSummaryResponse.Name)},
            t.category AS {nameof(DocumentTypeSummaryResponse.Category)},
            t.sort_order AS {nameof(DocumentTypeSummaryResponse.SortOrder)},
            t.allows_multiple_files AS {nameof(DocumentTypeSummaryResponse.AllowsMultipleFiles)},
            t.updated_on_utc AS {nameof(DocumentTypeSummaryResponse.UpdatedOnUtc)}
        FROM catalog.document_types t
        JOIN catalog.document_type_translations d ON d.document_type_id = t.id AND d.locale = @DefaultLocale
        ORDER BY t.category, t.sort_order, t.code
        """;

    public async Task<Result<IReadOnlyList<DocumentTypeSummaryResponse>>> Handle(
        GetAllDocumentTypesQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var documentTypes = await connection.QueryAsync<DocumentTypeSummaryResponse>(
            new CommandDefinition(Sql, new { DefaultLocale = Locales.Default }, cancellationToken: cancellationToken));

        return documentTypes.AsList();
    }
}
