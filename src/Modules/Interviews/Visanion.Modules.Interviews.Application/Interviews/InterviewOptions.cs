namespace Visanion.Modules.Interviews.Application.Interviews;

public sealed class InterviewOptions
{
    public const string SectionName = "Interviews";

    public int MaxTurns { get; init; } = 10;

    public int ReplyMaxOutputTokens { get; init; } = 400;

    public int FeedbackMaxOutputTokens { get; init; } = 4000;

    public int FeedbackMaxAttempts { get; init; } = 3;

    public int LiveSessionMaxMinutes { get; init; } = 10;
}
