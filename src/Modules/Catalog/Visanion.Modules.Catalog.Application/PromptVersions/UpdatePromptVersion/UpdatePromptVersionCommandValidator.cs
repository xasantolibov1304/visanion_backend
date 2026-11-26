namespace Visanion.Modules.Catalog.Application.PromptVersions.UpdatePromptVersion;

using FluentValidation;

internal sealed class UpdatePromptVersionCommandValidator : AbstractValidator<UpdatePromptVersionCommand>
{
    public UpdatePromptVersionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Text).NotEmpty().MaximumLength(PromptVersionLimits.TextMaxLength);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(PromptVersionLimits.DescriptionMaxLength);
    }
}
