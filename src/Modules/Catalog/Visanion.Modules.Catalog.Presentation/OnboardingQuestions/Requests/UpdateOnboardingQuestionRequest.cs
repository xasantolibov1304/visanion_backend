namespace Visanion.Modules.Catalog.Presentation.OnboardingQuestions.Requests;

internal sealed record UpdateOnboardingQuestionRequest
{
    public bool IsRequired { get; init; }
    public int SortOrder { get; init; }
    public bool IsActive { get; init; }
    public IReadOnlyDictionary<string, string> Texts { get; init; } = new Dictionary<string, string>();
}
