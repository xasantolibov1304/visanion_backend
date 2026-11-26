namespace Visanion.Modules.Catalog.Application.Countries.CreateCountry;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Catalog.Application.Translations;

internal sealed class CreateCountryCommandValidator : AbstractValidator<CreateCountryCommand>
{
    public CreateCountryCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().CountryCode();
        RuleFor(x => x.Names).Translations(CountryLimits.NameMaxLength);
    }
}
