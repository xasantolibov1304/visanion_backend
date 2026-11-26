namespace Visanion.Modules.Catalog.Application.Questions.UpdateQuestion;

using FluentValidation;
using Visanion.Modules.Catalog.Application.Translations;

internal sealed class UpdateQuestionCommandValidator : AbstractValidator<UpdateQuestionCommand>
{
    public UpdateQuestionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.SortOrder).InclusiveBetween(0, QuestionLimits.MaxSortOrder);
        RuleFor(x => x.Texts).Translations(QuestionLimits.TextMaxLength);
    }
}
