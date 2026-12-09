namespace Visanion.Modules.Catalog.Application.SuccessStories.DeleteSuccessStory;

using FluentValidation;

internal sealed class DeleteSuccessStoryCommandValidator : AbstractValidator<DeleteSuccessStoryCommand>
{
    public DeleteSuccessStoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
