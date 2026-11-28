namespace Visanion.Modules.Documents.Application.DocumentChecks.ViewUserDocumentCheck;

using FluentValidation;

internal sealed class ViewUserDocumentCheckCommandValidator : AbstractValidator<ViewUserDocumentCheckCommand>
{
    public ViewUserDocumentCheckCommandValidator()
    {
        RuleFor(x => x.DocumentCheckId).NotEmpty();
    }
}
