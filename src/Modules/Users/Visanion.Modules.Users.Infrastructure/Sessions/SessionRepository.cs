namespace Visanion.Modules.Users.Infrastructure.Sessions;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Users.Domain.Sessions;
using Visanion.Modules.Users.Infrastructure.Database;

internal sealed class SessionRepository(UsersDbContext dbContext) : ISessionRepository
{
    public async Task<Session?> GetByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken = default) =>
        await dbContext.Sessions.SingleOrDefaultAsync(
            x => x.RefreshTokenHash == refreshTokenHash || x.PreviousRefreshTokenHash == refreshTokenHash,
            cancellationToken);

    public void Insert(Session session) => dbContext.Sessions.Add(session);
}
