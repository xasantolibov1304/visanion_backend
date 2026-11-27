namespace Visanion.Modules.Interviews.Application.Interviews.GetMyInterview;

using FluentValidation;

internal sealed class GetMyInterviewQueryValidator : AbstractValidator<GetMyInterviewQuery>
{
    public GetMyInterviewQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
