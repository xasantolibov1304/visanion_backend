namespace Visanion.Modules.Interviews.Application.FeedbackReports.GetMyFeedback;

using FluentValidation;

internal sealed class GetMyFeedbackQueryValidator : AbstractValidator<GetMyFeedbackQuery>
{
    public GetMyFeedbackQueryValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
    }
}
