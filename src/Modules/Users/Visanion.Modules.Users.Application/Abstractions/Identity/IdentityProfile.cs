namespace Visanion.Modules.Users.Application.Abstractions.Identity;

using Visanion.Modules.Users.Domain.Users;

public sealed record IdentityProfile(
    string FirstName,
    string LastName,
    string CountryCode,
    string Locale,
    string TimeZone)
{
    public static IdentityProfile Of(User user) =>
        new(user.FirstName, user.LastName, user.CountryCode, user.PreferredLocale, user.TimeZone);
}
