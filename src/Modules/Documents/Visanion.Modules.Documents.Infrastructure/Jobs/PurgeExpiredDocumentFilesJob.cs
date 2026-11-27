namespace Visanion.Modules.Documents.Infrastructure.Jobs;

using MediatR;
using Visanion.Modules.Documents.Application.Documents.PurgeExpiredDocumentFiles;

public sealed class PurgeExpiredDocumentFilesJob(ISender sender)
{
    public async Task RunAsync(CancellationToken cancellationToken = default) =>
        await sender.Send(new PurgeExpiredDocumentFilesCommand(), cancellationToken);
}
