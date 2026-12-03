namespace Visanion.Modules.Interviews.Application.SocketTickets.RedeemSocketTicket;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Domain.SocketTickets;

public sealed record RedeemSocketTicketCommand(string Ticket, Guid InterviewId, SocketTicketPurpose Purpose) : ICommand<Guid>;

internal sealed class RedeemSocketTicketCommandHandler(
    ISocketTicketRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<RedeemSocketTicketCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RedeemSocketTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = await repository.GetByTokenHashAsync(SocketTicketToken.Hash(request.Ticket), cancellationToken);
        if (ticket is null)
        {
            return Result.Failure<Guid>(SocketTicketErrors.Invalid);
        }

        var consumed = await repository.TryRemoveAsync(ticket, cancellationToken);
        if (!consumed || !ticket.Admits(request.InterviewId, request.Purpose, dateTimeProvider.UtcNow))
        {
            return Result.Failure<Guid>(SocketTicketErrors.Invalid);
        }

        return Result.Success(ticket.UserId);
    }
}
