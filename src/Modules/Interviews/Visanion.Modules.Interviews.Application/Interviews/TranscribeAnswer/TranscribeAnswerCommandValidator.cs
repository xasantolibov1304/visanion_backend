namespace Visanion.Modules.Interviews.Application.Interviews.TranscribeAnswer;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed class TranscribeAnswerCommandValidator : AbstractValidator<TranscribeAnswerCommand>
{
    public TranscribeAnswerCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();

        RuleFor(x => x.Audio)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithError(InterviewErrors.SpeechNotRecognized)
            .Must(audio => audio.Length <= InterviewLimits.AudioMaxBytes).WithError(InterviewErrors.AudioTooLarge);

        RuleFor(x => x.ContentType)
            .Must(IsSupported)
            .WithError(InterviewErrors.AudioFormatUnsupported);
    }

    private static bool IsSupported(string contentType) =>
        InterviewLimits.AudioContentTypes.Contains(BaseType(contentType), StringComparer.OrdinalIgnoreCase);

    private static string BaseType(string contentType) => contentType.Split(';', 2)[0].Trim();
}
