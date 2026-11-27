namespace Visanion.Modules.Documents.Application.DocumentChecks.RunDocumentCheck;

using FluentValidation;

internal sealed class RunDocumentCheckCommandValidator : AbstractValidator<RunDocumentCheckCommand>
{
    public RunDocumentCheckCommandValidator()
    {
        RuleFor(x => x.DocumentCheckId).NotEmpty();
    }
}
