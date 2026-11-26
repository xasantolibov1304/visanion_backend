namespace Visanion.Modules.Users.Application.Abstractions.Catalog;

using Visanion.Common.Domain;

public interface ICatalogService
{
    Task<Result<IReadOnlyList<OnboardingQuestionDefinition>>> GetOnboardingQuestionsAsync(
        Guid visaTypeId,
        CancellationToken cancellationToken = default);
}

public sealed record OnboardingQuestionDefinition(string Key, OnboardingAnswerKind Kind, bool IsRequired);

public enum OnboardingAnswerKind
{
    Text,
    Number,
    Date,
    YesNo
}
