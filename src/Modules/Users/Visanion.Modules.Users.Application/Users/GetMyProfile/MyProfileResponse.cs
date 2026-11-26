namespace Visanion.Modules.Users.Application.Users.GetMyProfile;

public sealed record MyProfileResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string CountryCode,
    string PreferredLocale,
    string TimeZone,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc)
{
    public IReadOnlyList<ActiveConsentResponse> Consents { get; init; } = [];

    public MyOnboardingResponse? Onboarding { get; init; }
}
