namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.UpdateOnboardingQuestion;

using FluentValidation;
using Visanion.Modules.Catalog.Application.Translations;

internal sealed class UpdateOnboardingQuestionCommandValidator : AbstractValidator<UpdateOnboardingQuestionCommand>
{
    public UpdateOnboardingQuestionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.SortOrder).InclusiveBetween(0, OnboardingQuestionLimits.MaxSortOrder);
        RuleFor(x => x.Texts).Translations(OnboardingQuestionLimits.TextMaxLength);
    }
}
