namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetDocumentTypeName;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Domain.DocumentTypes;

public sealed record GetDocumentTypeNameQuery(string Code) : IQuery<string>;

internal sealed class GetDocumentTypeNameQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetDocumentTypeNameQuery, string>
{
    private const string Sql =
        """
        SELECT d.name
        FROM catalog.document_types t
        JOIN catalog.document_type_translations d ON d.document_type_id = t.id AND d.locale = @DefaultLocale
        WHERE t.code = @Code
        """;

    public async Task<Result<string>> Handle(GetDocumentTypeNameQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var name = await connection.QuerySingleOrDefaultAsync<string>(
            new CommandDefinition(
                Sql,
                new { request.Code, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        return name is null ? Result.Failure<string>(DocumentTypeErrors.NotFound) : name;
    }
}
