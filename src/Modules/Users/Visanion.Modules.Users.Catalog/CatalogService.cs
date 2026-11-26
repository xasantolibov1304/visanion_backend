namespace Visanion.Modules.Users.Catalog;

using MediatR;
using Visanion.Common.Application.Localization;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.OnboardingQuestions.GetOnboardingQuestions;
using Visanion.Modules.Catalog.Domain.OnboardingQuestions;
using Visanion.Modules.Users.Application.Abstractions.Catalog;

public sealed class CatalogService(ISender sender) : ICatalogService
{
    public async Task<Result<IReadOnlyList<OnboardingQuestionDefinition>>> GetOnboardingQuestionsAsync(
        Guid visaTypeId,
        CancellationToken cancellationToken = default)
    {
        var questions = await sender.Send(new GetOnboardingQuestionsQuery(visaTypeId, Locales.Default), cancellationToken);

        return questions.IsSuccess
            ? Result.Success<IReadOnlyList<OnboardingQuestionDefinition>>([.. questions.Data.Select(ToDefinition)])
            : Result.Failure<IReadOnlyList<OnboardingQuestionDefinition>>(questions.Error);
    }

    private static OnboardingQuestionDefinition ToDefinition(OnboardingQuestionResponse question) =>
        new(question.Key, ToKind(question.AnswerType), question.IsRequired);

    private static OnboardingAnswerKind ToKind(OnboardingAnswerType answerType) =>
        answerType switch
        {
            OnboardingAnswerType.Text => OnboardingAnswerKind.Text,
            OnboardingAnswerType.Number => OnboardingAnswerKind.Number,
            OnboardingAnswerType.Date => OnboardingAnswerKind.Date,
            OnboardingAnswerType.YesNo => OnboardingAnswerKind.YesNo,
            _ => throw new InvalidOperationException($"Onboarding answer type {answerType} has no mapping")
        };
}
