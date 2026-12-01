namespace Visanion.Modules.Users.Domain.Accounts;

public sealed class Account
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool EmailVerified { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static Account Create(Guid id, string email, bool emailVerified, DateTime utcNow) =>
        new()
        {
            Id = id,
            Email = email,
            EmailVerified = emailVerified,
            CreatedOnUtc = utcNow,
            UpdatedOnUtc = utcNow
        };

    public void Synchronize(string email, bool emailVerified, DateTime utcNow)
    {
        if (Email == email && EmailVerified == emailVerified)
        {
            return;
        }

        Email = email;
        EmailVerified = emailVerified;
        UpdatedOnUtc = utcNow;
    }
}
