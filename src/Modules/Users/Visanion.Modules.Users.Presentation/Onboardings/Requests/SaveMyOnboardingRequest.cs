namespace Visanion.Modules.Users.Presentation.Onboardings.Requests;

internal sealed record SaveMyOnboardingRequest
{
    public IReadOnlyDictionary<string, string?> Answers { get; init; } = new Dictionary<string, string?>();
}
