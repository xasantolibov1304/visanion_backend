namespace Visanion.Modules.Documents.Application.Documents.AnalyzeDocument;

using FluentValidation;

internal sealed class AnalyzeDocumentCommandValidator : AbstractValidator<AnalyzeDocumentCommand>
{
    public AnalyzeDocumentCommandValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
    }
}
