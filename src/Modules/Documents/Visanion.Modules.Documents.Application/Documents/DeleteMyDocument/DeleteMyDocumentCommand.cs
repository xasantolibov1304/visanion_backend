namespace Visanion.Modules.Documents.Application.Documents.DeleteMyDocument;

using Visanion.Common.Application.Files;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Domain.Documents;

public sealed record DeleteMyDocumentCommand(Guid DocumentId) : ICommand;

internal sealed class DeleteMyDocumentCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentRepository repository,
    ICurrentUser currentUser,
    IFileStorage fileStorage) : ICommandHandler<DeleteMyDocumentCommand>
{
    public async Task<Result> Handle(DeleteMyDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await repository.GetAsync(request.DocumentId, cancellationToken);
        if (document is null || !document.IsOwnedBy(currentUser.UserId))
        {
            return Result.Failure(DocumentErrors.NotFound);
        }

        if (document.HasFile)
        {
            await fileStorage.DeleteAsync(document.StorageKey, cancellationToken);
        }

        repository.Remove(document);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
