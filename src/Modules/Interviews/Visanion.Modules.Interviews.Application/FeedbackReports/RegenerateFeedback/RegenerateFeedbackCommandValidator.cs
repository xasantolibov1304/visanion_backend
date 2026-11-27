namespace Visanion.Modules.Interviews.Application.FeedbackReports.RegenerateFeedback;

using FluentValidation;

internal sealed class RegenerateFeedbackCommandValidator : AbstractValidator<RegenerateFeedbackCommand>
{
    public RegenerateFeedbackCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
    }
}
