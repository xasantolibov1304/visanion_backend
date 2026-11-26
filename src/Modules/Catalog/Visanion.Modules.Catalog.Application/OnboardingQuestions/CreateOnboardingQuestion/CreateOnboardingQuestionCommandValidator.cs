namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.CreateOnboardingQuestion;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.OnboardingQuestions;

internal sealed class CreateOnboardingQuestionCommandValidator : AbstractValidator<CreateOnboardingQuestionCommand>
{
    public CreateOnboardingQuestionCommandValidator()
    {
        RuleFor(x => x.VisaTypeId).NotEmpty();
        RuleFor(x => x.Key)
            .NotEmpty()
            .MaximumLength(OnboardingQuestionLimits.KeyMaxLength)
            .Matches(OnboardingQuestionLimits.KeyPattern).WithError(OnboardingQuestionErrors.KeyInvalid);
        RuleFor(x => x.AnswerType).IsInEnum();
        RuleFor(x => x.SortOrder).InclusiveBetween(0, OnboardingQuestionLimits.MaxSortOrder);
        RuleFor(x => x.Texts).Translations(OnboardingQuestionLimits.TextMaxLength);
    }
}
