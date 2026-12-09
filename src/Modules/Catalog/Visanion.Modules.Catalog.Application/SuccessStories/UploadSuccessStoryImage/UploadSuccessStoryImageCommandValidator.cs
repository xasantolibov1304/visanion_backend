namespace Visanion.Modules.Catalog.Application.SuccessStories.UploadSuccessStoryImage;

using FluentValidation;
using Visanion.Common.Application.Files;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Catalog.Domain.SuccessStories;

internal sealed class UploadSuccessStoryImageCommandValidator : AbstractValidator<UploadSuccessStoryImageCommand>
{
    public UploadSuccessStoryImageCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.ContentType)
            .Must(contentType => ImageFileTypes.Normalize(contentType) is not null)
            .WithError(SuccessStoryErrors.ImageTypeUnsupported);

        RuleFor(x => x.Content)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithError(SuccessStoryErrors.ImageEmpty)
            .Must(content => content.Length <= SuccessStoryLimits.ImageMaxBytes).WithError(SuccessStoryErrors.ImageTooLarge)
            .Must((command, content) => ImageFileTypes.Matches(content, command.ContentType))
            .WithError(SuccessStoryErrors.ImageTypeUnsupported);
    }
}
