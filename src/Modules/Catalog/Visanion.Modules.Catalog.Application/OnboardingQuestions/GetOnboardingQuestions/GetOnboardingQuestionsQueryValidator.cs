namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.GetOnboardingQuestions;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetOnboardingQuestionsQueryValidator : AbstractValidator<GetOnboardingQuestionsQuery>
{
    public GetOnboardingQuestionsQueryValidator()
    {
        RuleFor(x => x.VisaTypeId).NotEmpty();
        RuleFor(x => x.Locale).NotEmpty().LanguageCode();
    }
}
