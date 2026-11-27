namespace Visanion.Modules.Interviews.Application.FeedbackReports.GenerateFeedback;

using FluentValidation;

internal sealed class GenerateFeedbackCommandValidator : AbstractValidator<GenerateFeedbackCommand>
{
    public GenerateFeedbackCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
    }
}
