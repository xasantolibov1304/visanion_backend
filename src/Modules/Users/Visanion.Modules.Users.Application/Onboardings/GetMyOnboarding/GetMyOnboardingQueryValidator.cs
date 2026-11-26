namespace Visanion.Modules.Users.Application.Onboardings.GetMyOnboarding;

using FluentValidation;

internal sealed class GetMyOnboardingQueryValidator : AbstractValidator<GetMyOnboardingQuery>
{
    public GetMyOnboardingQueryValidator()
    {
        RuleFor(x => x.VisaTypeId).NotEmpty();
    }
}
