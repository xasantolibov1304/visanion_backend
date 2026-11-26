namespace Visanion.Modules.Users.Application.Users;

public interface IUserProfileInput
{
    string FirstName { get; }

    string LastName { get; }

    string CountryCode { get; }

    string PreferredLocale { get; }

    string TimeZone { get; }
}
