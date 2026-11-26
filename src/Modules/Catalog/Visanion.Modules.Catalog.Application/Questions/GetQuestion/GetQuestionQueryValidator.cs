namespace Visanion.Modules.Catalog.Application.Questions.GetQuestion;

using FluentValidation;

internal sealed class GetQuestionQueryValidator : AbstractValidator<GetQuestionQuery>
{
    public GetQuestionQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
