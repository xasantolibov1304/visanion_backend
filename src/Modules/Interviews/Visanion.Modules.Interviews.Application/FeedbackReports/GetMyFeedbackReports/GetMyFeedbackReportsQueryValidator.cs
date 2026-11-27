namespace Visanion.Modules.Interviews.Application.FeedbackReports.GetMyFeedbackReports;

using FluentValidation;

internal sealed class GetMyFeedbackReportsQueryValidator : AbstractValidator<GetMyFeedbackReportsQuery>
{
    public GetMyFeedbackReportsQueryValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
    }
}
