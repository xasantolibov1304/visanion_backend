namespace Visanion.Modules.Catalog.Application.SuccessStories.GetSuccessStory;

using FluentValidation;

internal sealed class GetSuccessStoryQueryValidator : AbstractValidator<GetSuccessStoryQuery>
{
    public GetSuccessStoryQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
