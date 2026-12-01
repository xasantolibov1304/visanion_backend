namespace Visanion.Modules.Catalog.Application.DocumentTypes.DeleteDocumentType;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.DocumentTypes;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record DeleteDocumentTypeCommand(Guid Id) : ICommand;

internal sealed class DeleteDocumentTypeCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentTypeRepository repository,
    IVisaTypeRepository visaTypes) : ICommandHandler<DeleteDocumentTypeCommand>
{
    public async Task<Result> Handle(DeleteDocumentTypeCommand request, CancellationToken cancellationToken)
    {
        var documentType = await repository.GetAsync(request.Id, cancellationToken);
        if (documentType is null)
        {
            return Result.Failure(DocumentTypeErrors.NotFound);
        }

        if (await visaTypes.AnyRequiresDocumentTypeAsync(documentType.Code, cancellationToken))
        {
            return Result.Failure(DocumentTypeErrors.InUse);
        }

        repository.Remove(documentType);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
