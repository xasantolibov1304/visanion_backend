namespace Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentCheck;

using FluentValidation;

internal sealed class GetMyDocumentCheckQueryValidator : AbstractValidator<GetMyDocumentCheckQuery>
{
    public GetMyDocumentCheckQueryValidator()
    {
        RuleFor(x => x.DocumentCheckId).NotEmpty();
    }
}
