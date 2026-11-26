namespace Visanion.Common.Infrastructure.Outbox;

internal sealed class OutboxOptions
{
    internal const string SectionName = "Outbox";

    public int BatchSize { get; init; } = 10;

    public int MaxAttempts { get; init; } = 5;

    public string Cron { get; init; } = "* * * * *";
}
