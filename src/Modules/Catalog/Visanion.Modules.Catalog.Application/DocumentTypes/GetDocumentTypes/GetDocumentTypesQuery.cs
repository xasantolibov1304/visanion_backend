namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetDocumentTypes;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetDocumentTypesQuery(string Locale) : IQuery<IReadOnlyList<DocumentTypeResponse>>;

internal sealed class GetDocumentTypesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetDocumentTypesQuery, IReadOnlyList<DocumentTypeResponse>>
{
    private const string Sql =
        $"""
        SELECT
            t.code AS {nameof(DocumentTypeResponse.Code)},
            COALESCE(n.name, d.name) AS {nameof(DocumentTypeResponse.Name)},
            t.category AS {nameof(DocumentTypeResponse.Category)},
            t.sort_order AS {nameof(DocumentTypeResponse.SortOrder)},
            t.allows_multiple_files AS {nameof(DocumentTypeResponse.AllowsMultipleFiles)}
        FROM catalog.document_types t
        JOIN catalog.document_type_translations d ON d.document_type_id = t.id AND d.locale = @DefaultLocale
        LEFT JOIN catalog.document_type_translations n ON n.document_type_id = t.id AND n.locale = @Locale
        ORDER BY t.category, t.sort_order, t.code
        """;

    public async Task<Result<IReadOnlyList<DocumentTypeResponse>>> Handle(
        GetDocumentTypesQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var documentTypes = await connection.QueryAsync<DocumentTypeResponse>(
            new CommandDefinition(
                Sql,
                new { request.Locale, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        return documentTypes.AsList();
    }
}
