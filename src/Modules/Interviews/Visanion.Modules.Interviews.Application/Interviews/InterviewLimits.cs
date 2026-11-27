namespace Visanion.Modules.Interviews.Application.Interviews;

public static class InterviewLimits
{
    public const int AnswerMaxLength = 2000;
    public const int CountryCodeLength = 2;
    public const int VisaTypeCodeMaxLength = 16;
    public const int LanguageMaxLength = 8;
    public const int FailureCodeMaxLength = 64;
    public const int AudioMaxBytes = 4 * 1024 * 1024;

    public static readonly IReadOnlyCollection<string> AudioContentTypes =
    [
        "audio/webm",
        "audio/ogg",
        "audio/mpeg",
        "audio/mp3",
        "audio/mp4",
        "audio/wav",
        "audio/x-wav",
        "audio/aac",
        "audio/flac"
    ];
}
