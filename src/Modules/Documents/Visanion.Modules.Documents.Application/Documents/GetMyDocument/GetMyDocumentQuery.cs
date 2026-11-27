namespace Visanion.Modules.Documents.Application.Documents.GetMyDocument;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Application.Documents.GetMyDocuments;
using Visanion.Modules.Documents.Domain.Documents;

public sealed record GetMyDocumentQuery(Guid DocumentId) : IQuery<DocumentResponse>;

internal sealed class GetMyDocumentQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyDocumentQuery, DocumentResponse>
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

    public async Task<Result<DocumentResponse>> Handle(GetMyDocumentQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var document = await connection.QuerySingleOrDefaultAsync<DocumentSummaryResponse>(
            new CommandDefinition(
                DocumentSql,
                new { request.DocumentId, currentUser.UserId },
                cancellationToken: cancellationToken));

        if (document is null)
        {
            return Result.Failure<DocumentResponse>(DocumentErrors.NotFound);
        }

        var fields = await connection.QueryAsync<ExtractedFieldResponse>(
            new CommandDefinition(FieldsSql, new { request.DocumentId }, cancellationToken: cancellationToken));

        return new DocumentResponse(document, fields.AsList());
    }
}
