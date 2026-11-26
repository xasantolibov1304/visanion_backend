namespace Visanion.Common.Infrastructure.Outbox;

using Hangfire;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

internal sealed class OutboxJobRegistrar(
    IRecurringJobManager recurringJobManager,
    IEnumerable<OutboxSchema> schemas,
    IOptions<OutboxOptions> options) : IHostedService
{
    private const string JobIdPrefix = "outbox-";

    public Task StartAsync(CancellationToken cancellationToken)
    {
        foreach (var schemaName in schemas.Select(schema => schema.Name))
        {
            recurringJobManager.AddOrUpdate<OutboxProcessor>(
                JobIdPrefix + schemaName,
                processor => processor.ProcessAsync(schemaName, CancellationToken.None),
                options.Value.Cron);
        }

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
