namespace Visanion.Modules.Catalog.Application.Questions.GetQuestionBank;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetQuestionBankQueryValidator : AbstractValidator<GetQuestionBankQuery>
{
    public GetQuestionBankQueryValidator()
    {
        RuleFor(x => x.VisaTypeId).NotEmpty();
        RuleFor(x => x.Locale).NotEmpty().LanguageCode();
    }
}
