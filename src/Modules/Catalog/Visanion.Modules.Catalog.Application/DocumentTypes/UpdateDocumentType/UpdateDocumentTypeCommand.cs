namespace Visanion.Modules.Catalog.Application.DocumentTypes.UpdateDocumentType;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.DocumentTypes;

public sealed record UpdateDocumentTypeCommand(
    Guid Id,
    DocumentCategory Category,
    int SortOrder,
    bool AllowsMultipleFiles,
    IReadOnlyDictionary<string, string> Names) : ICommand, IDocumentTypeInput;

internal sealed class UpdateDocumentTypeCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentTypeRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateDocumentTypeCommand>
{
    public async Task<Result> Handle(UpdateDocumentTypeCommand request, CancellationToken cancellationToken)
    {
        var documentType = await repository.GetAsync(request.Id, cancellationToken);
        if (documentType is null)
        {
            return Result.Failure(DocumentTypeErrors.NotFound);
        }

        documentType.Change(
            request.Category,
            request.SortOrder,
            request.AllowsMultipleFiles,
            request.Names.Trimmed(),
            dateTimeProvider.UtcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
