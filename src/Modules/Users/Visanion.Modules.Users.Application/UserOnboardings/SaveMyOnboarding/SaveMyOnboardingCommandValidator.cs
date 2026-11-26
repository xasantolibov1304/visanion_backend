namespace Visanion.Modules.Users.Application.UserOnboardings.SaveMyOnboarding;

using FluentValidation;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Users.Domain.UserOnboardings;

internal sealed class SaveMyOnboardingCommandValidator : AbstractValidator<SaveMyOnboardingCommand>
{
    public SaveMyOnboardingCommandValidator(ITimeZoneContext timeZoneContext)
    {
        RuleFor(x => x.VisaTypeId).NotEmpty();
        RuleFor(x => x.Ds160Status).IsInEnum();
        RuleFor(x => x.PreviousVisaOutcome).IsInEnum();
        RuleFor(x => x.EnglishLevel).IsInEnum();

        RuleFor(x => x.ReadyDocuments).NotNull();
        RuleForEach(x => x.ReadyDocuments).IsInEnum();

        RuleFor(x => x.Concerns)
            .NotNull()
            .Must(concerns => concerns.Distinct().Count() <= UserOnboardingLimits.MaxConcerns)
            .WithError(UserOnboardingErrors.TooManyConcerns);
        RuleForEach(x => x.Concerns).IsInEnum();

        When(x => x.Ds160Status == Ds160Status.Submitted, () =>
        {
            RuleFor(x => x.InterviewBooking)
                .NotNull().WithError(UserOnboardingErrors.InterviewBookingRequired)
                .IsInEnum();
        });

        When(x => x.Ds160Status == Ds160Status.Submitted && x.InterviewBooking == InterviewBooking.Scheduled, () =>
        {
            RuleFor(x => x.InterviewDate)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithError(UserOnboardingErrors.InterviewDateRequired)
                .Must(date => date >= timeZoneContext.Today()).WithError(UserOnboardingErrors.InterviewDateInPast);
        });

        When(x => x.PreviousVisaOutcome == PreviousVisaOutcome.Refused, () =>
        {
            RuleFor(x => x.RefusalCount)
                .NotNull().WithError(UserOnboardingErrors.RefusalCountRequired)
                .InclusiveBetween(1, UserOnboardingLimits.MaxRefusalCount);
            RuleFor(x => x.LastRefusedOn)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithError(UserOnboardingErrors.LastRefusalDateRequired)
                .Must(date => date <= timeZoneContext.Today()).WithError(UserOnboardingErrors.LastRefusalDateInFuture);
        });
    }
}
