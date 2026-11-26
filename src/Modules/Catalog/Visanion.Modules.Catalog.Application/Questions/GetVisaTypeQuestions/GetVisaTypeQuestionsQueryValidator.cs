namespace Visanion.Modules.Catalog.Application.Questions.GetVisaTypeQuestions;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Catalog.Application.VisaTypes;

internal sealed class GetVisaTypeQuestionsQueryValidator : AbstractValidator<GetVisaTypeQuestionsQuery>
{
    public GetVisaTypeQuestionsQueryValidator()
    {
        RuleFor(x => x.CountryCode).NotEmpty().CountryCode();
        RuleFor(x => x.VisaTypeCode).NotEmpty().MaximumLength(VisaTypeLimits.CodeMaxLength);
        RuleFor(x => x.Locale).NotEmpty().LanguageCode();
    }
}
