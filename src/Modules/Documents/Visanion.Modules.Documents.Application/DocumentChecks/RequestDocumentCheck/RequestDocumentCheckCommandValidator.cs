namespace Visanion.Modules.Documents.Application.DocumentChecks.RequestDocumentCheck;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class RequestDocumentCheckCommandValidator : AbstractValidator<RequestDocumentCheckCommand>
{
    public RequestDocumentCheckCommandValidator()
    {
        RuleFor(x => x.CountryCode).NotEmpty().CountryCode();
        RuleFor(x => x.VisaTypeCode).NotEmpty().MaximumLength(DocumentLimits.VisaTypeCodeMaxLength);
        RuleFor(x => x.Language).NotEmpty().LanguageCode();
    }
}
