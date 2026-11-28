namespace Visanion.Modules.Interviews.Application.Interviews.ViewUserInterview;

using FluentValidation;

internal sealed class ViewUserInterviewCommandValidator : AbstractValidator<ViewUserInterviewCommand>
{
    public ViewUserInterviewCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
    }
}
