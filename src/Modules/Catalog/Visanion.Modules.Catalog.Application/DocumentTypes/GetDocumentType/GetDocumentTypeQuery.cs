namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetDocumentType;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Domain.DocumentTypes;

public sealed record GetDocumentTypeQuery(Guid Id) : IQuery<DocumentTypeDetailsResponse>;

internal sealed class GetDocumentTypeQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetDocumentTypeQuery, DocumentTypeDetailsResponse>
{
    private const string DocumentTypeSql =
        $"""
        SELECT
            t.id AS {nameof(DocumentTypeDetailsResponse.Id)},
            t.code AS {nameof(DocumentTypeDetailsResponse.Code)},
            t.category AS {nameof(DocumentTypeDetailsResponse.Category)},
            t.sort_order AS {nameof(DocumentTypeDetailsResponse.SortOrder)},
            t.allows_multiple_files AS {nameof(DocumentTypeDetailsResponse.AllowsMultipleFiles)},
            t.created_on_utc AS {nameof(DocumentTypeDetailsResponse.CreatedOnUtc)},
            t.updated_on_utc AS {nameof(DocumentTypeDetailsResponse.UpdatedOnUtc)}
        FROM catalog.document_types t
        WHERE t.id = @Id
        """;

    private const string NamesSql =
        """
        SELECT n.locale, n.name
        FROM catalog.document_type_translations n
        WHERE n.document_type_id = @OwnerId
        """;

    public async Task<Result<DocumentTypeDetailsResponse>> Handle(GetDocumentTypeQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var documentType = await connection.QuerySingleOrDefaultAsync<DocumentTypeDetailsResponse>(
            new CommandDefinition(DocumentTypeSql, new { request.Id }, cancellationToken: cancellationToken));

        if (documentType is null)
        {
            return Result.Failure<DocumentTypeDetailsResponse>(DocumentTypeErrors.NotFound);
        }

        return documentType with
        {
            Names = await TranslationReader.ReadAsync(connection, NamesSql, documentType.Id, cancellationToken)
        };
    }
}
