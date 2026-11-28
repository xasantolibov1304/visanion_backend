namespace Visanion.Modules.Documents.Application.Documents;

using System.Data.Common;
using Dapper;
using Visanion.Modules.Documents.Application.Documents.GetMyDocument;
using Visanion.Modules.Documents.Application.Documents.GetMyDocuments;

internal static class DocumentReader
{
    private const string DocumentSql =
        $"""
        SELECT
        {DocumentColumns.Sql}
        FROM documents.documents d
        WHERE d.id = @DocumentId
          AND d.user_id = @UserId
        """;

    private const string FieldsSql =
        $"""
        SELECT
            f.field AS {nameof(ExtractedFieldResponse.Field)},
            f.value AS {nameof(ExtractedFieldResponse.Value)}
        FROM documents.extracted_fields f
        WHERE f.document_id = @DocumentId
        ORDER BY f.field
        """;

    public static async Task<DocumentResponse?> ReadOwnedAsync(
        DbConnection connection,
        Guid documentId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var document = await connection.QuerySingleOrDefaultAsync<DocumentSummaryResponse>(
            new CommandDefinition(
                DocumentSql,
                new { DocumentId = documentId, UserId = userId },
                cancellationToken: cancellationToken));

        if (document is null)
        {
            return null;
        }

        var fields = await connection.QueryAsync<ExtractedFieldResponse>(
            new CommandDefinition(FieldsSql, new { DocumentId = documentId }, cancellationToken: cancellationToken));

        return new DocumentResponse(document, fields.AsList());
    }
}
