namespace Visanion.Modules.Billing.Application.InterviewCharges.ConsumeInterviewCredit;

using FluentValidation;

internal sealed class ConsumeInterviewCreditCommandValidator : AbstractValidator<ConsumeInterviewCreditCommand>
{
    public ConsumeInterviewCreditCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.AnsweredTurns).GreaterThanOrEqualTo(0);
    }
}
