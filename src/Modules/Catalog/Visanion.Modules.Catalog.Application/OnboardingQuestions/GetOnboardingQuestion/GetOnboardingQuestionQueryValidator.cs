namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.GetOnboardingQuestion;

using FluentValidation;

internal sealed class GetOnboardingQuestionQueryValidator : AbstractValidator<GetOnboardingQuestionQuery>
{
    public GetOnboardingQuestionQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
