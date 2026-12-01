namespace Visanion.Modules.Documents.Application.Documents.UploadDocument;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Documents.Domain.Documents;

internal sealed class UploadDocumentCommandValidator : AbstractValidator<UploadDocumentCommand>
{
    public UploadDocumentCommandValidator()
    {
        RuleFor(x => x.CountryCode).NotEmpty().CountryCode();
        RuleFor(x => x.VisaTypeCode).NotEmpty().MaximumLength(DocumentLimits.VisaTypeCodeMaxLength);
        RuleFor(x => x.Kind).NotEmpty().MaximumLength(DocumentLimits.KindMaxLength);
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(DocumentLimits.FileNameMaxLength);

        RuleFor(x => x.ContentType)
            .Must(contentType => DocumentFileTypes.Normalize(contentType) is not null)
            .WithError(DocumentErrors.FileTypeUnsupported);

        RuleFor(x => x.Content)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithError(DocumentErrors.FileEmpty)
            .Must(content => content.Length <= DocumentLimits.FileMaxBytes).WithError(DocumentErrors.FileTooLarge)
            .Must((command, content) => DocumentFileTypes.Matches(content, command.ContentType))
            .WithError(DocumentErrors.FileTypeUnsupported);
    }
}
