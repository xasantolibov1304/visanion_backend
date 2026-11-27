namespace Visanion.Modules.Interviews.Application.FeedbackReports.GetFeedbackReports;

using FluentValidation;

internal sealed class GetFeedbackReportsQueryValidator : AbstractValidator<GetFeedbackReportsQuery>
{
    public GetFeedbackReportsQueryValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
    }
}
