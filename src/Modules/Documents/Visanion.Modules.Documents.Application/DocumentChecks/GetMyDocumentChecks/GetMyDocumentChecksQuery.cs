namespace Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentChecks;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;

public sealed record GetMyDocumentChecksQuery(string? CountryCode = null, string? VisaTypeCode = null)
    : IQuery<IReadOnlyList<DocumentCheckSummaryResponse>>;

internal sealed class GetMyDocumentChecksQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyDocumentChecksQuery, IReadOnlyList<DocumentCheckSummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
        {DocumentCheckColumns.Sql}
        FROM documents.document_checks c
        WHERE c.user_id = @UserId
          AND (@CountryCode::text IS NULL OR c.country_code = @CountryCode)
          AND (@VisaTypeCode::text IS NULL OR c.visa_type_code = @VisaTypeCode)
        ORDER BY c.requested_on_utc DESC
        """;

    public async Task<Result<IReadOnlyList<DocumentCheckSummaryResponse>>> Handle(
        GetMyDocumentChecksQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var checks = await connection.QueryAsync<DocumentCheckSummaryResponse>(
            new CommandDefinition(
                Sql,
                new { currentUser.UserId, request.CountryCode, request.VisaTypeCode },
                cancellationToken: cancellationToken));

        return checks.AsList();
    }
}
