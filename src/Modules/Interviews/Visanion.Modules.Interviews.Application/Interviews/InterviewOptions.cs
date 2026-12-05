namespace Visanion.Modules.Interviews.Application.Interviews;

using Visanion.Modules.Interviews.Domain.Interviews;

public sealed class InterviewOptions
{
    public const string SectionName = "Interviews";

    public int MinTurns { get; init; } = 4;

    public int MaxTurns { get; init; } = 12;

    public int OffTopicWarningLimit { get; init; } = 2;

    public int WrongLanguageWarningLimit { get; init; } = 1;

    public int ReplyMaxOutputTokens { get; init; } = 400;

    public int FeedbackMaxOutputTokens { get; init; } = 4000;

    public int FeedbackMaxAttempts { get; init; } = 3;

    public int LiveSessionMaxMinutes { get; init; } = 10;

    public int FeedbackDiscussionSilenceSeconds { get; init; } = 10;

    public int SocketTicketSeconds { get; init; } = 60;

    public string SocketTicketPurgeCron { get; init; } = "*/15 * * * *";

    public int ReadinessInterviews { get; init; } = 3;

    public int ReadinessWindow { get; init; } = 5;

    public int WarningLimit(ConductViolation violation) =>
        violation switch
        {
            ConductViolation.OffTopic => OffTopicWarningLimit,
            ConductViolation.WrongLanguage => WrongLanguageWarningLimit,
            _ => 0
        };
}
