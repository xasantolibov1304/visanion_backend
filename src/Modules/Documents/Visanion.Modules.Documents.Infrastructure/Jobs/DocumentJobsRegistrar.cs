namespace Visanion.Modules.Documents.Infrastructure.Jobs;

using Hangfire;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Visanion.Modules.Documents.Application;

internal sealed class DocumentJobsRegistrar(
    IRecurringJobManager recurringJobManager,
    IOptions<DocumentOptions> options) : IHostedService
{
    private const string PurgeJobId = "documents-purge-expired-files";

    public Task StartAsync(CancellationToken cancellationToken)
    {
        recurringJobManager.AddOrUpdate<PurgeExpiredDocumentFilesJob>(
            PurgeJobId,
            job => job.RunAsync(CancellationToken.None),
            options.Value.PurgeCron);

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
