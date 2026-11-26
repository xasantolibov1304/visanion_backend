namespace Visanion.Modules.Catalog.Application.PromptVersions.GetActivePrompt;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Catalog.Application.VisaTypes;

internal sealed class GetActivePromptQueryValidator : AbstractValidator<GetActivePromptQuery>
{
    public GetActivePromptQueryValidator()
    {
        RuleFor(x => x.Purpose).IsInEnum();
        RuleFor(x => x.CountryCode).NotEmpty().CountryCode();
        RuleFor(x => x.VisaTypeCode).NotEmpty().MaximumLength(VisaTypeLimits.CodeMaxLength);
    }
}
