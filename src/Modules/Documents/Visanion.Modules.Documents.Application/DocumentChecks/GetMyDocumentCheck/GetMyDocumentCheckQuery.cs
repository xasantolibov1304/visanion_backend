namespace Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentCheck;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentChecks;
using Visanion.Modules.Documents.Domain.DocumentChecks;

public sealed record GetMyDocumentCheckQuery(Guid DocumentCheckId) : IQuery<DocumentCheckResponse>;

internal sealed class GetMyDocumentCheckQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyDocumentCheckQuery, DocumentCheckResponse>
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

    public async Task<Result<DocumentCheckResponse>> Handle(GetMyDocumentCheckQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var check = await connection.QuerySingleOrDefaultAsync<DocumentCheckSummaryResponse>(
            new CommandDefinition(
                CheckSql,
                new { request.DocumentCheckId, currentUser.UserId },
                cancellationToken: cancellationToken));

        if (check is null)
        {
            return Result.Failure<DocumentCheckResponse>(DocumentCheckErrors.NotFound);
        }

        var parameters = new { request.DocumentCheckId };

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
