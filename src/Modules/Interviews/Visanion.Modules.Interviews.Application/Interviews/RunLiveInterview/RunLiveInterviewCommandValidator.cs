namespace Visanion.Modules.Interviews.Application.Interviews.RunLiveInterview;

using FluentValidation;

internal sealed class RunLiveInterviewCommandValidator : AbstractValidator<RunLiveInterviewCommand>
{
    public RunLiveInterviewCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
        RuleFor(x => x.Channel).NotNull();
    }
}
