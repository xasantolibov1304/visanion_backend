namespace Visanion.Modules.Documents.Application;

public sealed class DocumentOptions
{
    public const string SectionName = "Documents";

    public int FileRetentionDays { get; init; } = 30;

    public int DownloadUrlMinutes { get; init; } = 5;

    public int ExtractionMaxOutputTokens { get; init; } = 2000;

    public int CheckMaxOutputTokens { get; init; } = 4000;

    public int MaxAttempts { get; init; } = 3;

    public int PurgeBatchSize { get; init; } = 100;

    public string PurgeCron { get; init; } = "0 * * * *";
}
