namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetDocumentTypeTerms;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Domain.DocumentTypes;

public sealed record GetDocumentTypeTermsQuery(string Code) : IQuery<DocumentTypeTermsResponse>;

internal sealed class GetDocumentTypeTermsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetDocumentTypeTermsQuery, DocumentTypeTermsResponse>
{
    private const string Sql =
        $"""
        SELECT
            d.name AS {nameof(DocumentTypeTermsResponse.Name)},
            t.allows_multiple_files AS {nameof(DocumentTypeTermsResponse.AllowsMultipleFiles)}
        FROM catalog.document_types t
        JOIN catalog.document_type_translations d ON d.document_type_id = t.id AND d.locale = @DefaultLocale
        WHERE t.code = @Code
        """;

    public async Task<Result<DocumentTypeTermsResponse>> Handle(
        GetDocumentTypeTermsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var terms = await connection.QuerySingleOrDefaultAsync<DocumentTypeTermsResponse>(
            new CommandDefinition(
                Sql,
                new { request.Code, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        return terms is null ? Result.Failure<DocumentTypeTermsResponse>(DocumentTypeErrors.NotFound) : terms;
    }
}
