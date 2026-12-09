namespace Visanion.Modules.Catalog.Application.SuccessStories;

using FluentValidation;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Catalog.Domain.SuccessStories;

internal sealed class SuccessStoryInputValidator : AbstractValidator<ISuccessStoryInput>
{
    public SuccessStoryInputValidator()
    {
        RuleFor(x => x.VisaTypeId).NotEmpty();
        RuleFor(x => x.SortOrder).InclusiveBetween(0, SuccessStoryLimits.MaxSortOrder);
        RuleFor(x => x.Cities).Translations(SuccessStoryLimits.CityMaxLength);
        RuleFor(x => x.Titles).Translations(SuccessStoryLimits.TitleMaxLength);
        RuleFor(x => x.Bodies).Translations(SuccessStoryLimits.BodyMaxLength);
        RuleFor(x => x.Titles)
            .Must((input, titles) => HaveTheSameLanguages(input.Cities, titles, input.Bodies))
            .WithError(SuccessStoryErrors.TranslationIncomplete);
    }

    private static bool HaveTheSameLanguages(
        IReadOnlyDictionary<string, string>? cities,
        IReadOnlyDictionary<string, string>? titles,
        IReadOnlyDictionary<string, string>? bodies) =>
        cities is null || titles is null || bodies is null
        || (titles.Keys.ToHashSet().SetEquals(cities.Keys) && titles.Keys.ToHashSet().SetEquals(bodies.Keys));
}
