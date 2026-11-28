namespace Visanion.Modules.Documents.Application.DocumentChecks.GetUserDocumentChecks;

using FluentValidation;

internal sealed class GetUserDocumentChecksQueryValidator : AbstractValidator<GetUserDocumentChecksQuery>
{
    public GetUserDocumentChecksQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
