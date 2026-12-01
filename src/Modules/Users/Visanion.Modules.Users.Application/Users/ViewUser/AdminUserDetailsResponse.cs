namespace Visanion.Modules.Users.Application.Users.ViewUser;

using Visanion.Modules.Users.Application.Users.GetMyProfile;

public sealed record AdminUserDetailsResponse(
    Guid Id,
    string Email,
    bool EmailConfirmed,
    IReadOnlyList<string> Roles)
{
    public AdminSignInResponse? SignIn { get; init; }

    public AdminUserProfileResponse? Profile { get; init; }

    public IReadOnlyList<AdminConsentResponse> Consents { get; init; } = [];

    public MyOnboardingResponse? Onboarding { get; init; }
}
