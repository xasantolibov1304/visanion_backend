namespace Visanion.Modules.Users.Application.Users.ViewUser;

public sealed record AdminUserProfileResponse(
    string FirstName,
    string LastName,
    string CountryCode,
    string PreferredLocale,
    string TimeZone,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc);
