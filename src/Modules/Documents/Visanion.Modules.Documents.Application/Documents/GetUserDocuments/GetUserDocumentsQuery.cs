namespace Visanion.Modules.Documents.Application.Documents.GetUserDocuments;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Documents.GetMyDocuments;

public sealed record GetUserDocumentsQuery(Guid UserId) : IQuery<IReadOnlyList<DocumentSummaryResponse>>;

internal sealed class GetUserDocumentsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetUserDocumentsQuery, IReadOnlyList<DocumentSummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
        {DocumentColumns.Sql}
        FROM documents.documents d
        WHERE d.user_id = @UserId
        ORDER BY d.uploaded_on_utc DESC
        """;

    public async Task<Result<IReadOnlyList<DocumentSummaryResponse>>> Handle(
        GetUserDocumentsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var items = await connection.QueryAsync<DocumentSummaryResponse>(
            new CommandDefinition(Sql, new { request.UserId }, cancellationToken: cancellationToken));

        return items.AsList();
    }
}
