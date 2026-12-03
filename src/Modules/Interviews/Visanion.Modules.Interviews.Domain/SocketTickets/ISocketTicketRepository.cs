namespace Visanion.Modules.Interviews.Domain.SocketTickets;

public interface ISocketTicketRepository
{
    Task<SocketTicket?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    void Insert(SocketTicket ticket);

    Task<bool> TryRemoveAsync(SocketTicket ticket, CancellationToken cancellationToken = default);

    Task RemoveExpiredAsync(DateTime utcNow, CancellationToken cancellationToken = default);

    Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default);
}
