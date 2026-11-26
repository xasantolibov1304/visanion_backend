namespace Visanion.Modules.Users.Domain.Sessions;

using Visanion.Common.Domain;

public sealed class Session
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string RefreshTokenHash { get; set; } = string.Empty;
    public string? PreviousRefreshTokenHash { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime RefreshedOnUtc { get; set; }
    public DateTime ExpiresOnUtc { get; set; }
    public DateTime? RevokedOnUtc { get; set; }

    public static Session Start(Guid userId, string refreshTokenHash, DateTime utcNow, TimeSpan lifetime) =>
        new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RefreshTokenHash = refreshTokenHash,
            CreatedOnUtc = utcNow,
            RefreshedOnUtc = utcNow,
            ExpiresOnUtc = utcNow + lifetime
        };

    public bool IsActive(DateTime utcNow) => RevokedOnUtc is null && utcNow < ExpiresOnUtc;

    public Result Refresh(string presentedTokenHash, string nextTokenHash, DateTime utcNow, TimeSpan lifetime)
    {
        if (presentedTokenHash == PreviousRefreshTokenHash)
        {
            Revoke(utcNow);
            return Result.Failure(SessionErrors.Invalid);
        }

        if (presentedTokenHash != RefreshTokenHash || !IsActive(utcNow))
        {
            return Result.Failure(SessionErrors.Invalid);
        }

        PreviousRefreshTokenHash = RefreshTokenHash;
        RefreshTokenHash = nextTokenHash;
        RefreshedOnUtc = utcNow;
        ExpiresOnUtc = utcNow + lifetime;

        return Result.Success();
    }

    public void Revoke(DateTime utcNow) => RevokedOnUtc ??= utcNow;
}
