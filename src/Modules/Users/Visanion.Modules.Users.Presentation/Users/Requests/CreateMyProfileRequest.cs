namespace Visanion.Modules.Users.Presentation.Users.Requests;

internal sealed record CreateMyProfileRequest
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string CountryCode { get; init; } = string.Empty;
    public string PreferredLocale { get; init; } = string.Empty;
    public string TimeZone { get; init; } = string.Empty;
}
