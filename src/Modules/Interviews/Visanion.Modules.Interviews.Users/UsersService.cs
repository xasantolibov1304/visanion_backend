namespace Visanion.Modules.Interviews.Users;

using MediatR;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Users.Application.Users.GetApplicantProfile;
using Visanion.Modules.Users.Application.Users.GetMyProfile;

public sealed class UsersService(ISender sender) : IUsersService
{
    public async Task<Result<ApplicantProfile>> GetApplicantProfileAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var profile = await sender.Send(new GetApplicantProfileQuery(userId), cancellationToken);

        return profile.IsSuccess
            ? new ApplicantProfile(
                profile.Data.CountryCode,
                profile.Data.HasAiProcessingConsent,
                ToOnboarding(profile.Data.Onboarding))
            : Result.Failure<ApplicantProfile>(profile.Error);
    }

    private static ApplicantOnboarding? ToOnboarding(MyOnboardingResponse? onboarding) =>
        onboarding is null
            ? null
            : new ApplicantOnboarding(
                onboarding.Ds160Status.ToString(),
                onboarding.InterviewBooking?.ToString(),
                onboarding.InterviewDate,
                [.. onboarding.ReadyDocuments.Select(document => document.ToString())],
                onboarding.PreviousVisaOutcome.ToString(),
                onboarding.RefusalCount,
                onboarding.LastRefusedOn,
                onboarding.EnglishLevel.ToString(),
                [.. onboarding.Concerns.Select(concern => concern.ToString())]);
}
