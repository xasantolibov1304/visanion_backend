namespace Visanion.Modules.Catalog.Presentation.OnboardingQuestions.Requests;

using Visanion.Modules.Catalog.Domain.OnboardingQuestions;

internal sealed record CreateOnboardingQuestionRequest
{
    public Guid VisaTypeId { get; init; }
    public string Key { get; init; } = string.Empty;
    public OnboardingAnswerType AnswerType { get; init; }
    public bool IsRequired { get; init; }
    public int SortOrder { get; init; }
    public IReadOnlyDictionary<string, string> Texts { get; init; } = new Dictionary<string, string>();
}
