namespace Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentCheck;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Domain.DocumentChecks;

public sealed record GetMyDocumentCheckQuery(Guid DocumentCheckId) : IQuery<DocumentCheckResponse>;

internal sealed class GetMyDocumentCheckQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyDocumentCheckQuery, DocumentCheckResponse>
{
    public async Task<Result<DocumentCheckResponse>> Handle(GetMyDocumentCheckQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var check = await DocumentCheckReader.ReadOwnedAsync(
            connection,
            request.DocumentCheckId,
            currentUser.UserId,
            cancellationToken);

        return check is null
            ? Result.Failure<DocumentCheckResponse>(DocumentCheckErrors.NotFound)
            : check;
    }
}
