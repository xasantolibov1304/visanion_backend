namespace Visanion.Modules.Users.Application.Onboardings.GetMyOnboarding;

public sealed record MyOnboardingResponse(Guid VisaTypeId, DateTime CreatedOnUtc, DateTime UpdatedOnUtc)
{
    public IReadOnlyDictionary<string, string> Answers { get; init; } = new Dictionary<string, string>();
}
