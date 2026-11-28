namespace Visanion.Modules.Documents.Application.DocumentChecks.GetUserDocumentChecks;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentChecks;

public sealed record GetUserDocumentChecksQuery(Guid UserId) : IQuery<IReadOnlyList<DocumentCheckSummaryResponse>>;

internal sealed class GetUserDocumentChecksQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetUserDocumentChecksQuery, IReadOnlyList<DocumentCheckSummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
        {DocumentCheckColumns.Sql}
        FROM documents.document_checks c
        WHERE c.user_id = @UserId
        ORDER BY c.requested_on_utc DESC
        """;

    public async Task<Result<IReadOnlyList<DocumentCheckSummaryResponse>>> Handle(
        GetUserDocumentChecksQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var items = await connection.QueryAsync<DocumentCheckSummaryResponse>(
            new CommandDefinition(Sql, new { request.UserId }, cancellationToken: cancellationToken));

        return items.AsList();
    }
}
