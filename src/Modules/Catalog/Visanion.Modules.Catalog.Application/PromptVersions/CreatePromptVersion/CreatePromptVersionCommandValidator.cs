namespace Visanion.Modules.Catalog.Application.PromptVersions.CreatePromptVersion;

using FluentValidation;

internal sealed class CreatePromptVersionCommandValidator : AbstractValidator<CreatePromptVersionCommand>
{
    public CreatePromptVersionCommandValidator()
    {
        RuleFor(x => x.Purpose).IsInEnum();
        RuleFor(x => x.VisaTypeId).NotEmpty();
        RuleFor(x => x.Text).NotEmpty().MaximumLength(PromptVersionLimits.TextMaxLength);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(PromptVersionLimits.DescriptionMaxLength);
    }
}
