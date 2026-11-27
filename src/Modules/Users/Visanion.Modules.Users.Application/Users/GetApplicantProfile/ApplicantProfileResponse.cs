namespace Visanion.Modules.Users.Application.Users.GetApplicantProfile;

using Visanion.Modules.Users.Application.Users.GetMyProfile;

public sealed record ApplicantProfileResponse(
    string CountryCode,
    bool HasAiProcessingConsent,
    MyOnboardingResponse? Onboarding);
