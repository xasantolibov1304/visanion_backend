namespace Visanion.Modules.Documents.Application.Documents.PurgeExpiredDocumentFiles;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Files;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Domain.Documents;

public sealed record PurgeExpiredDocumentFilesCommand : ICommand;

internal sealed class PurgeExpiredDocumentFilesCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentRepository repository,
    IFileStorage fileStorage,
    IDateTimeProvider dateTimeProvider,
    IOptions<DocumentOptions> options) : ICommandHandler<PurgeExpiredDocumentFilesCommand>
{
    public async Task<Result> Handle(PurgeExpiredDocumentFilesCommand request, CancellationToken cancellationToken)
    {
        var utcNow = dateTimeProvider.UtcNow;

        var documentIds = await repository.GetIdsWithExpiredFilesAsync(utcNow, options.Value.PurgeBatchSize, cancellationToken);
        if (documentIds.Count == 0)
        {
            return Result.Success();
        }

        foreach (var documentId in documentIds)
        {
            var document = await repository.GetAsync(documentId, cancellationToken);
            if (document is not { HasFile: true })
            {
                continue;
            }

            await fileStorage.DeleteAsync(document.StorageKey, cancellationToken);
            document.MarkFileDeleted(utcNow);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
