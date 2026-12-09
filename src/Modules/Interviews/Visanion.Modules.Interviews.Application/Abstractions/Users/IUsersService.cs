namespace Visanion.Modules.Interviews.Application.Abstractions.Users;

using Visanion.Common.Domain;

public interface IUsersService
{
    Task<Result<ApplicantProfile>> GetApplicantProfileAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Result<string>> GetPublicNameAsync(Guid userId, CancellationToken cancellationToken = default);
}

public sealed record ApplicantProfile(string CountryCode, bool HasAiProcessingConsent, ApplicantOnboarding? Onboarding);

public sealed record ApplicantOnboarding(
    string Ds160Status,
    string? InterviewBooking,
    DateOnly? InterviewDate,
    IReadOnlyList<string> ReadyDocuments,
    string PreviousVisaOutcome,
    int? RefusalCount,
    DateOnly? LastRefusedOn,
    string EnglishLevel,
    IReadOnlyList<string> Concerns);
