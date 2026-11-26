namespace Visanion.Modules.Catalog.Application.PromptVersions.GetPromptVersion;

using FluentValidation;

internal sealed class GetPromptVersionQueryValidator : AbstractValidator<GetPromptVersionQuery>
{
    public GetPromptVersionQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
