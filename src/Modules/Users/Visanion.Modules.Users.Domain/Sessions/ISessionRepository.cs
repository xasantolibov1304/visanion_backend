namespace Visanion.Modules.Users.Domain.Sessions;

public interface ISessionRepository
{
    Task<Session?> GetByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken = default);

    void Insert(Session session);
}
