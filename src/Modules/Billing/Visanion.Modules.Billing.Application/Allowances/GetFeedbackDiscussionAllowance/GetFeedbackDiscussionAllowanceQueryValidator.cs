namespace Visanion.Modules.Billing.Application.Allowances.GetFeedbackDiscussionAllowance;

using FluentValidation;

internal sealed class GetFeedbackDiscussionAllowanceQueryValidator : AbstractValidator<GetFeedbackDiscussionAllowanceQuery>
{
    public GetFeedbackDiscussionAllowanceQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.InterviewId).NotEmpty();
    }
}
