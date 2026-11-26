namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.GetAllOnboardingQuestions;

using FluentValidation;

internal sealed class GetAllOnboardingQuestionsQueryValidator : AbstractValidator<GetAllOnboardingQuestionsQuery>
{
    public GetAllOnboardingQuestionsQueryValidator()
    {
        RuleFor(x => x.VisaTypeId).NotEmpty();
    }
}
