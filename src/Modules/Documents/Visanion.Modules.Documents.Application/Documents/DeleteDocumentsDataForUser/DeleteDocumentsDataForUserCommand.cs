namespace Visanion.Modules.Documents.Application.Documents.DeleteDocumentsDataForUser;

using Visanion.Common.Application.Files;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.DocumentUsages;

public sealed record DeleteDocumentsDataForUserCommand(Guid UserId) : ICommand;

internal sealed class DeleteDocumentsDataForUserCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentRepository documents,
    IDocumentCheckRepository checks,
    IDocumentUsageRepository usages,
    IFileStorage fileStorage) : ICommandHandler<DeleteDocumentsDataForUserCommand>
{
    public async Task<Result> Handle(DeleteDocumentsDataForUserCommand request, CancellationToken cancellationToken)
    {
        foreach (var key in await documents.GetStoredFileKeysAsync(request.UserId, cancellationToken))
        {
            await fileStorage.DeleteAsync(key, cancellationToken);
        }

        await documents.RemoveAllForUserAsync(request.UserId, cancellationToken);
        await checks.RemoveAllForUserAsync(request.UserId, cancellationToken);
        await usages.RemoveForUserAsync(request.UserId, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
