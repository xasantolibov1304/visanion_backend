namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.GetOnboardingQuestions;

using Visanion.Modules.Catalog.Domain.OnboardingQuestions;

public sealed record OnboardingQuestionResponse(
    string Key,
    OnboardingAnswerType AnswerType,
    bool IsRequired,
    string Text);
