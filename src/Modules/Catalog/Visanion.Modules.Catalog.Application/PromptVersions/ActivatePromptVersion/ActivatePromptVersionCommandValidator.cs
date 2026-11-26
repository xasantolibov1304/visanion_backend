namespace Visanion.Modules.Catalog.Application.PromptVersions.ActivatePromptVersion;

using FluentValidation;

internal sealed class ActivatePromptVersionCommandValidator : AbstractValidator<ActivatePromptVersionCommand>
{
    public ActivatePromptVersionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
