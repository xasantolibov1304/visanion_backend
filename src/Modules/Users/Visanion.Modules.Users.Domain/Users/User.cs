namespace Visanion.Modules.Users.Domain.Users;

using Visanion.Modules.Users.Domain.UserConsents;
using Visanion.Modules.Users.Domain.UserRoles;

public sealed class User
{
    private readonly List<UserConsent> _consents = [];
    private readonly List<UserRole> _roles = [];

    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string PreferredLocale { get; set; } = string.Empty;
    public string TimeZone { get; set; } = string.Empty;
    public IReadOnlyCollection<UserConsent> Consents => _consents;
    public IReadOnlyCollection<UserRole> Roles => _roles;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static User Create(
        Guid id,
        string firstName,
        string lastName,
        string countryCode,
        string preferredLocale,
        string timeZone,
        DateTime utcNow) =>
        new()
        {
            Id = id,
            FirstName = firstName,
            LastName = lastName,
            CountryCode = countryCode,
            PreferredLocale = preferredLocale,
            TimeZone = timeZone,
            CreatedOnUtc = utcNow,
            UpdatedOnUtc = utcNow
        };

    public void UpdateProfile(
        string firstName,
        string lastName,
        string countryCode,
        string preferredLocale,
        string timeZone,
        DateTime utcNow)
    {
        FirstName = firstName;
        LastName = lastName;
        CountryCode = countryCode;
        PreferredLocale = preferredLocale;
        TimeZone = timeZone;
        UpdatedOnUtc = utcNow;
    }

    public bool HasRole(string role) => _roles.Exists(userRole => userRole.Role == role);

    public void SetRoles(IReadOnlyCollection<string> roles)
    {
        _roles.RemoveAll(userRole => !roles.Contains(userRole.Role));

        foreach (var role in roles.Where(role => !HasRole(role)))
        {
            _roles.Add(new UserRole { UserId = Id, Role = role });
        }
    }

    public bool HasActiveConsent(ConsentType type) => ActiveConsent(type) is not null;

    public void GrantConsent(ConsentType type, string version, DateTime utcNow)
    {
        var active = ActiveConsent(type);
        if (active is not null && active.Version == version)
        {
            return;
        }

        active?.Withdraw(utcNow);

        _consents.Add(UserConsent.Grant(Id, type, version, utcNow));
    }

    public void WithdrawConsent(ConsentType type, DateTime utcNow) => ActiveConsent(type)?.Withdraw(utcNow);

    private UserConsent? ActiveConsent(ConsentType type) =>
        _consents.SingleOrDefault(consent => consent.Type == type && consent.IsActive);
}
