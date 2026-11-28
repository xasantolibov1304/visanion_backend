namespace Visanion.Modules.Documents.Application.DocumentChecks.ViewUserDocumentCheck;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Auditing;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentCheck;
using Visanion.Modules.Documents.Domain.DocumentChecks;

public sealed record ViewUserDocumentCheckCommand(Guid DocumentCheckId) : ICommand<DocumentCheckResponse>;

internal sealed class ViewUserDocumentCheckCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentCheckRepository repository,
    IAuditLog auditLog,
    IDbConnectionFactory dbConnectionFactory) : ICommandHandler<ViewUserDocumentCheckCommand, DocumentCheckResponse>
{
    public async Task<Result<DocumentCheckResponse>> Handle(ViewUserDocumentCheckCommand request, CancellationToken cancellationToken)
    {
        var owned = await repository.GetAsync(request.DocumentCheckId, cancellationToken);
        if (owned is null)
        {
            return Result.Failure<DocumentCheckResponse>(DocumentCheckErrors.NotFound);
        }

        auditLog.RecordView(owned.UserId, AuditedResources.DocumentCheck, owned.Id);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var response = await DocumentCheckReader.ReadOwnedAsync(connection, owned.Id, owned.UserId, cancellationToken);

        return response is null
            ? Result.Failure<DocumentCheckResponse>(DocumentCheckErrors.NotFound)
            : response;
    }
}
