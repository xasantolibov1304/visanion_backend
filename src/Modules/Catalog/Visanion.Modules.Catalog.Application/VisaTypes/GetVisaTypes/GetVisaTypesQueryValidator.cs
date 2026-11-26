namespace Visanion.Modules.Catalog.Application.VisaTypes.GetVisaTypes;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetVisaTypesQueryValidator : AbstractValidator<GetVisaTypesQuery>
{
    public GetVisaTypesQueryValidator()
    {
        RuleFor(x => x.CountryCode).NotEmpty().CountryCode();
        RuleFor(x => x.Locale).NotEmpty().LanguageCode();
    }
}
