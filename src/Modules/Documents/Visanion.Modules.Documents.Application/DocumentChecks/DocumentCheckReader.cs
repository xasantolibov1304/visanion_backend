namespace Visanion.Modules.Documents.Application.DocumentChecks;

using System.Data.Common;
using Dapper;
using Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentCheck;
using Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentChecks;

internal static class DocumentCheckReader
{
    private const string CheckSql =
        $"""
        SELECT
        {DocumentCheckColumns.Sql}
        FROM documents.document_checks c
        WHERE c.id = @DocumentCheckId
          AND c.user_id = @UserId
        """;

    private const string DetailsSql =
        $"""
        SELECT
            c.summary AS {nameof(CheckDetailsRow.Summary)},
            c.document_ids AS {nameof(CheckDetailsRow.DocumentIds)}
        FROM documents.document_checks c
        WHERE c.id = @DocumentCheckId
        """;

    private const string FindingsSql =
        $"""
        SELECT
            f.number AS {nameof(DocumentFindingResponse.Number)},
            f.severity AS {nameof(DocumentFindingResponse.Severity)},
            f.title AS {nameof(DocumentFindingResponse.Title)},
            f.detail AS {nameof(DocumentFindingResponse.Detail)}
        FROM documents.document_findings f
        WHERE f.document_check_id = @DocumentCheckId
        ORDER BY f.number
        """;

    public static async Task<DocumentCheckResponse?> ReadOwnedAsync(
        DbConnection connection,
        Guid documentCheckId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var check = await connection.QuerySingleOrDefaultAsync<DocumentCheckSummaryResponse>(
            new CommandDefinition(
                CheckSql,
                new { DocumentCheckId = documentCheckId, UserId = userId },
                cancellationToken: cancellationToken));

        if (check is null)
        {
            return null;
        }

        var parameters = new { DocumentCheckId = documentCheckId };

        var details = await connection.QuerySingleAsync<CheckDetailsRow>(
            new CommandDefinition(DetailsSql, parameters, cancellationToken: cancellationToken));

        var findings = await connection.QueryAsync<DocumentFindingResponse>(
            new CommandDefinition(FindingsSql, parameters, cancellationToken: cancellationToken));

        return new DocumentCheckResponse(check, details.Summary, details.DocumentIds, findings.AsList());
    }

    private sealed class CheckDetailsRow
    {
        public string? Summary { get; init; }
        public Guid[] DocumentIds { get; init; } = [];
    }
}
