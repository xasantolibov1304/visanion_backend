namespace Visanion.Modules.Catalog.Application.DocumentTypes.CreateDocumentType;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.DocumentTypes;

public sealed record CreateDocumentTypeCommand(
    string Code,
    DocumentCategory Category,
    int SortOrder,
    bool AllowsMultipleFiles,
    IReadOnlyDictionary<string, string> Names) : ICommand<Guid>, IDocumentTypeInput;

internal sealed class CreateDocumentTypeCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentTypeRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<CreateDocumentTypeCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateDocumentTypeCommand request, CancellationToken cancellationToken)
    {
        if (await repository.IsCodeTakenAsync(request.Code, cancellationToken))
        {
            return Result.Failure<Guid>(DocumentTypeErrors.CodeTaken);
        }

        var documentType = DocumentType.Create(
            request.Code,
            request.Category,
            request.SortOrder,
            request.AllowsMultipleFiles,
            request.Names.Trimmed(),
            dateTimeProvider.UtcNow);

        repository.Insert(documentType);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return documentType.Id;
    }
}
