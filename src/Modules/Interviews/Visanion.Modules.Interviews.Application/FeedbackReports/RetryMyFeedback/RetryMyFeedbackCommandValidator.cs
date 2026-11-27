namespace Visanion.Modules.Interviews.Application.FeedbackReports.RetryMyFeedback;

using FluentValidation;

internal sealed class RetryMyFeedbackCommandValidator : AbstractValidator<RetryMyFeedbackCommand>
{
    public RetryMyFeedbackCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
    }
}
