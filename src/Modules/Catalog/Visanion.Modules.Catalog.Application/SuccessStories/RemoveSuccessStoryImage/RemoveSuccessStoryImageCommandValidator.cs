namespace Visanion.Modules.Catalog.Application.SuccessStories.RemoveSuccessStoryImage;

using FluentValidation;

internal sealed class RemoveSuccessStoryImageCommandValidator : AbstractValidator<RemoveSuccessStoryImageCommand>
{
    public RemoveSuccessStoryImageCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
