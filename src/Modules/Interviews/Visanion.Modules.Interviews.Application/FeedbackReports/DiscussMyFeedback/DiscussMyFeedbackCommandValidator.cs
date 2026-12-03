namespace Visanion.Modules.Interviews.Application.FeedbackReports.DiscussMyFeedback;

using FluentValidation;

internal sealed class DiscussMyFeedbackCommandValidator : AbstractValidator<DiscussMyFeedbackCommand>
{
    public DiscussMyFeedbackCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
        RuleFor(x => x.Channel).NotNull();
    }
}
