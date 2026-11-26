namespace Visanion.Modules.Catalog.Application.Questions.CreateQuestion;

using FluentValidation;
using Visanion.Modules.Catalog.Application.Translations;

internal sealed class CreateQuestionCommandValidator : AbstractValidator<CreateQuestionCommand>
{
    public CreateQuestionCommandValidator()
    {
        RuleFor(x => x.VisaTypeId).NotEmpty();
        RuleFor(x => x.SortOrder).InclusiveBetween(0, QuestionLimits.MaxSortOrder);
        RuleFor(x => x.Texts).Translations(QuestionLimits.TextMaxLength);
    }
}
