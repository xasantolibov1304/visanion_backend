namespace Visanion.Modules.Catalog.Application.SuccessStories.CreateSuccessStory;

using FluentValidation;

internal sealed class CreateSuccessStoryCommandValidator : AbstractValidator<CreateSuccessStoryCommand>
{
    public CreateSuccessStoryCommandValidator()
    {
        Include(new SuccessStoryInputValidator());
    }
}
