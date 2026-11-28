namespace Visanion.Modules.Documents.Application.Documents.GetMyDocument;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Domain.Documents;

public sealed record GetMyDocumentQuery(Guid DocumentId) : IQuery<DocumentResponse>;

internal sealed class GetMyDocumentQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyDocumentQuery, DocumentResponse>
{
    public async Task<Result<DocumentResponse>> Handle(GetMyDocumentQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var document = await DocumentReader.ReadOwnedAsync(connection, request.DocumentId, currentUser.UserId, cancellationToken);

        return document is null
            ? Result.Failure<DocumentResponse>(DocumentErrors.NotFound)
            : document;
    }
}
