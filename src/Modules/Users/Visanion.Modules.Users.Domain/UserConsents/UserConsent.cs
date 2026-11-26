namespace Visanion.Modules.Users.Domain.UserConsents;

public sealed class UserConsent
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public ConsentType Type { get; set; }
    public string Version { get; set; } = string.Empty;
    public DateTime GrantedOnUtc { get; set; }
    public DateTime? WithdrawnOnUtc { get; set; }

    public bool IsActive => WithdrawnOnUtc is null;

    internal static UserConsent Grant(Guid userId, ConsentType type, string version, DateTime utcNow) =>
        new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Type = type,
            Version = version,
            GrantedOnUtc = utcNow
        };

    internal void Withdraw(DateTime utcNow) => WithdrawnOnUtc ??= utcNow;
}
