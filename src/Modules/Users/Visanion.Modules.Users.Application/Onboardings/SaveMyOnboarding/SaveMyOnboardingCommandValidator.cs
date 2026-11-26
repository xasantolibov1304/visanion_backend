namespace Visanion.Modules.Users.Application.Onboardings.SaveMyOnboarding;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Users.Domain.Onboardings;

internal sealed class SaveMyOnboardingCommandValidator : AbstractValidator<SaveMyOnboardingCommand>
{
    public SaveMyOnboardingCommandValidator()
    {
        RuleFor(x => x.VisaTypeId).NotEmpty();
        RuleFor(x => x.Answers)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(answers => answers.Count <= OnboardingLimits.MaxAnswers).WithError(OnboardingErrors.AnswerUnknown)
            .Must(answers => answers.Keys.All(key => key.Length <= OnboardingLimits.QuestionKeyMaxLength))
            .WithError(OnboardingErrors.AnswerUnknown)
            .Must(answers => answers.Values.All(value => value is null || value.Trim().Length <= OnboardingLimits.AnswerMaxLength))
            .WithError(OnboardingErrors.AnswerTooLong);
    }
}
