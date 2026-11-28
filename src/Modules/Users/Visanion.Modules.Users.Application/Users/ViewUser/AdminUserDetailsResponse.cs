namespace Visanion.Modules.Users.Application.Users.ViewUser;

using Visanion.Modules.Users.Application.Users.GetMyProfile;

public sealed record AdminUserDetailsResponse(
    Guid Id,
    string Email,
    bool EmailConfirmed,
    DateTime? LockedOutUntilUtc,
    int FailedSignInCount,
    IReadOnlyList<string> Roles,
    int ActiveSessionCount,
    DateTime? LastSignInOnUtc)
{
    public AdminUserProfileResponse? Profile { get; init; }

    public IReadOnlyList<AdminConsentResponse> Consents { get; init; } = [];

    public MyOnboardingResponse? Onboarding { get; init; }
}
