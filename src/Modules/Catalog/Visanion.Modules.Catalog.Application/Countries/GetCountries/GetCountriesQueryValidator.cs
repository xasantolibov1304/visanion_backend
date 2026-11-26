namespace Visanion.Modules.Catalog.Application.Countries.GetCountries;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetCountriesQueryValidator : AbstractValidator<GetCountriesQuery>
{
    public GetCountriesQueryValidator()
    {
        RuleFor(x => x.Locale).NotEmpty().LanguageCode();
    }
}
