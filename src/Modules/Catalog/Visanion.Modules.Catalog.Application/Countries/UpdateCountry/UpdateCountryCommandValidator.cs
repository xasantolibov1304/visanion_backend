namespace Visanion.Modules.Catalog.Application.Countries.UpdateCountry;

using FluentValidation;
using Visanion.Common.Application.Localization;

internal sealed class UpdateCountryCommandValidator : AbstractValidator<UpdateCountryCommand>
{
    public UpdateCountryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Names).Translations(CountryLimits.NameMaxLength);
    }
}
