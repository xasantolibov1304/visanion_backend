namespace Visanion.Modules.Documents.Application.Documents.GetDocumentFacts;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.ExtractedFields;

public sealed record GetDocumentFactsQuery(Guid UserId, string CountryCode, string VisaTypeCode)
    : IQuery<IReadOnlyList<DocumentFactsResponse>>;

internal sealed class GetDocumentFactsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetDocumentFactsQuery, IReadOnlyList<DocumentFactsResponse>>
{
    private const string Sql =
        $"""
        SELECT
            d.id AS {nameof(FactRow.DocumentId)},
            d.kind AS {nameof(FactRow.Kind)},
            f.field AS {nameof(FactRow.Field)},
            f.value AS {nameof(FactRow.Value)}
        FROM documents.documents d
        JOIN documents.extracted_fields f ON f.document_id = d.id
        WHERE d.user_id = @UserId
          AND d.country_code = @CountryCode
          AND d.visa_type_code = @VisaTypeCode
          AND d.status = @Ready
          AND d.kind_matches
          AND f.field = ANY(@SharedFields)
        ORDER BY d.uploaded_on_utc, f.field
        """;

    private static readonly int[] SharedFieldValues = [.. SharedDocumentFields.All.Select(field => (int)field)];

    public async Task<Result<IReadOnlyList<DocumentFactsResponse>>> Handle(
        GetDocumentFactsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var rows = await connection.QueryAsync<FactRow>(
            new CommandDefinition(
                Sql,
                new
                {
                    request.UserId,
                    request.CountryCode,
                    request.VisaTypeCode,
                    Ready = (int)DocumentStatus.Ready,
                    SharedFields = SharedFieldValues
                },
                cancellationToken: cancellationToken));

        return rows
            .GroupBy(row => (row.DocumentId, row.Kind))
            .Select(document => new DocumentFactsResponse(
                document.Key.DocumentId,
                document.Key.Kind,
                [.. document.Select(row => new DocumentFactResponse(row.Field, row.Value))]))
            .ToList();
    }

    private sealed class FactRow
    {
        public Guid DocumentId { get; init; }
        public string Kind { get; init; } = string.Empty;
        public DocumentField Field { get; init; }
        public string Value { get; init; } = string.Empty;
    }
}
