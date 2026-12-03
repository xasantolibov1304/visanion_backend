namespace Visanion.Modules.Interviews.Infrastructure.SocketTickets;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Interviews.Domain.SocketTickets;
using Visanion.Modules.Interviews.Infrastructure.Database;

internal sealed class SocketTicketRepository(InterviewsDbContext dbContext) : ISocketTicketRepository
{
    public async Task<SocketTicket?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        await dbContext.SocketTickets
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

    public void Insert(SocketTicket ticket) => dbContext.SocketTickets.Add(ticket);

    public async Task<bool> TryRemoveAsync(SocketTicket ticket, CancellationToken cancellationToken = default) =>
        await dbContext.SocketTickets
            .Where(x => x.Id == ticket.Id)
            .ExecuteDeleteAsync(cancellationToken) == 1;

    public async Task RemoveExpiredAsync(DateTime utcNow, CancellationToken cancellationToken = default) =>
        await dbContext.SocketTickets
            .Where(x => x.ExpiresOnUtc <= utcNow)
            .ExecuteDeleteAsync(cancellationToken);

    public async Task RemoveAllForUserAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.SocketTickets
            .Where(x => x.UserId == userId)
            .ExecuteDeleteAsync(cancellationToken);
}
