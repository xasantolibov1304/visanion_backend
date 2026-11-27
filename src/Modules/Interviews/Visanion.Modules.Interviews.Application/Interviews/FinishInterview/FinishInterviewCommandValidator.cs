namespace Visanion.Modules.Interviews.Application.Interviews.FinishInterview;

using FluentValidation;

internal sealed class FinishInterviewCommandValidator : AbstractValidator<FinishInterviewCommand>
{
    public FinishInterviewCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
    }
}
