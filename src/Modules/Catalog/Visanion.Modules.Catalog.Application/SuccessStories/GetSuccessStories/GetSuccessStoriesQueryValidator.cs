namespace Visanion.Modules.Catalog.Application.SuccessStories.GetSuccessStories;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetSuccessStoriesQueryValidator : AbstractValidator<GetSuccessStoriesQuery>
{
    public GetSuccessStoriesQueryValidator()
    {
        RuleFor(x => x.Locale).NotEmpty().LanguageCode();
    }
}
