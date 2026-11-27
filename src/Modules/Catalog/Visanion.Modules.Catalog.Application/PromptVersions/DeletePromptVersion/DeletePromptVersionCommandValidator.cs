namespace Visanion.Modules.Catalog.Application.PromptVersions.DeletePromptVersion;

using FluentValidation;

internal sealed class DeletePromptVersionCommandValidator : AbstractValidator<DeletePromptVersionCommand>
{
    public DeletePromptVersionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
