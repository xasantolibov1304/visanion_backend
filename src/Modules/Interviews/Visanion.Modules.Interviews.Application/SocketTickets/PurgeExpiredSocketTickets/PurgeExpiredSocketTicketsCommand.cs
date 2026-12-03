namespace Visanion.Modules.Interviews.Application.SocketTickets.PurgeExpiredSocketTickets;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Domain.SocketTickets;

public sealed record PurgeExpiredSocketTicketsCommand : ICommand;

internal sealed class PurgeExpiredSocketTicketsCommandHandler(
    ISocketTicketRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<PurgeExpiredSocketTicketsCommand>
{
    public async Task<Result> Handle(PurgeExpiredSocketTicketsCommand request, CancellationToken cancellationToken)
    {
        await repository.RemoveExpiredAsync(dateTimeProvider.UtcNow, cancellationToken);

        return Result.Success();
    }
}
