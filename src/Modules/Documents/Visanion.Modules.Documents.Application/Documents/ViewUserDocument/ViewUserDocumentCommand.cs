namespace Visanion.Modules.Documents.Application.Documents.ViewUserDocument;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Auditing;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Application.Documents.GetMyDocument;
using Visanion.Modules.Documents.Domain.Documents;

public sealed record ViewUserDocumentCommand(Guid DocumentId) : ICommand<DocumentResponse>;

internal sealed class ViewUserDocumentCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentRepository repository,
    IAuditLog auditLog,
    IDbConnectionFactory dbConnectionFactory) : ICommandHandler<ViewUserDocumentCommand, DocumentResponse>
{
    public async Task<Result<DocumentResponse>> Handle(ViewUserDocumentCommand request, CancellationToken cancellationToken)
    {
        var owned = await repository.GetAsync(request.DocumentId, cancellationToken);
        if (owned is null)
        {
            return Result.Failure<DocumentResponse>(DocumentErrors.NotFound);
        }

        auditLog.RecordView(owned.UserId, AuditedResources.Document, owned.Id);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var response = await DocumentReader.ReadOwnedAsync(connection, owned.Id, owned.UserId, cancellationToken);

        return response is null
            ? Result.Failure<DocumentResponse>(DocumentErrors.NotFound)
            : response;
    }
}
