namespace Visanion.Modules.Interviews.Infrastructure.Jobs;

using MediatR;
using Visanion.Modules.Interviews.Application.SocketTickets.PurgeExpiredSocketTickets;

public sealed class PurgeExpiredSocketTicketsJob(ISender sender)
{
    public async Task RunAsync(CancellationToken cancellationToken = default) =>
        await sender.Send(new PurgeExpiredSocketTicketsCommand(), cancellationToken);
}
