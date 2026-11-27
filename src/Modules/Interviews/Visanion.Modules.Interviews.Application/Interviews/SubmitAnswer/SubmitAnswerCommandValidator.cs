namespace Visanion.Modules.Interviews.Application.Interviews.SubmitAnswer;

using FluentValidation;

internal sealed class SubmitAnswerCommandValidator : AbstractValidator<SubmitAnswerCommand>
{
    public SubmitAnswerCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
        RuleFor(x => x.Text).NotEmpty().MaximumLength(InterviewLimits.AnswerMaxLength);
    }
}
