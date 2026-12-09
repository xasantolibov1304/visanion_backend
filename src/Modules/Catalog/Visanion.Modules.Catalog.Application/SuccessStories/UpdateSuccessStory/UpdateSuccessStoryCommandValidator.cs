namespace Visanion.Modules.Catalog.Application.SuccessStories.UpdateSuccessStory;

using FluentValidation;

internal sealed class UpdateSuccessStoryCommandValidator : AbstractValidator<UpdateSuccessStoryCommand>
{
    public UpdateSuccessStoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        Include(new SuccessStoryInputValidator());
    }
}
