namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.GetAllOnboardingQuestions;

using Visanion.Modules.Catalog.Domain.OnboardingQuestions;

public sealed record OnboardingQuestionSummaryResponse(
    Guid Id,
    string Key,
    OnboardingAnswerType AnswerType,
    string Text,
    bool IsRequired,
    int SortOrder,
    bool IsActive);
