namespace Visanion.Modules.Interviews.Infrastructure.Jobs;

using Hangfire;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Visanion.Modules.Interviews.Application.Interviews;

internal sealed class InterviewJobsRegistrar(
    IRecurringJobManager recurringJobManager,
    IOptions<InterviewOptions> options) : IHostedService
{
    private const string PurgeSocketTicketsJobId = "interviews-purge-expired-socket-tickets";

    public Task StartAsync(CancellationToken cancellationToken)
    {
        recurringJobManager.AddOrUpdate<PurgeExpiredSocketTicketsJob>(
            PurgeSocketTicketsJobId,
            job => job.RunAsync(CancellationToken.None),
            options.Value.SocketTicketPurgeCron);

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
