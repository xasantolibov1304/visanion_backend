namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.GetOnboardingQuestion;

using Visanion.Modules.Catalog.Domain.OnboardingQuestions;

public sealed record OnboardingQuestionDetailsResponse(
    Guid Id,
    Guid VisaTypeId,
    string Key,
    OnboardingAnswerType AnswerType,
    bool IsRequired,
    int SortOrder,
    bool IsActive,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc)
{
    public IReadOnlyDictionary<string, string> Texts { get; init; } = new Dictionary<string, string>();
}
