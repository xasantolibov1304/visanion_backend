namespace Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentChecks;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetMyDocumentChecksQueryValidator : AbstractValidator<GetMyDocumentChecksQuery>
{
    public GetMyDocumentChecksQueryValidator()
    {
        RuleFor(x => x.CountryCode).CountryCode();
        RuleFor(x => x.VisaTypeCode).MaximumLength(DocumentLimits.VisaTypeCodeMaxLength);
    }
}
