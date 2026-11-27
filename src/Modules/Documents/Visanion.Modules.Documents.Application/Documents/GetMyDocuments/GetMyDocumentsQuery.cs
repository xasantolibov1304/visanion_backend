namespace Visanion.Modules.Documents.Application.Documents.GetMyDocuments;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;

public sealed record GetMyDocumentsQuery(string? CountryCode = null, string? VisaTypeCode = null)
    : IQuery<IReadOnlyList<DocumentSummaryResponse>>;

internal sealed class GetMyDocumentsQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyDocumentsQuery, IReadOnlyList<DocumentSummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
        {DocumentColumns.Sql}
        FROM documents.documents d
        WHERE d.user_id = @UserId
          AND (@CountryCode::text IS NULL OR d.country_code = @CountryCode)
          AND (@VisaTypeCode::text IS NULL OR d.visa_type_code = @VisaTypeCode)
        ORDER BY d.uploaded_on_utc DESC
        """;

    public async Task<Result<IReadOnlyList<DocumentSummaryResponse>>> Handle(
        GetMyDocumentsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var documents = await connection.QueryAsync<DocumentSummaryResponse>(
            new CommandDefinition(
                Sql,
                new { currentUser.UserId, request.CountryCode, request.VisaTypeCode },
                cancellationToken: cancellationToken));

        return documents.AsList();
    }
}
