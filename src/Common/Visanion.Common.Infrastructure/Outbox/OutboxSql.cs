namespace Visanion.Common.Infrastructure.Outbox;

using System.Collections.Concurrent;
using System.Text.RegularExpressions;

internal sealed partial record OutboxSql(string SelectPending, string MarkProcessed, string MarkFailed)
{
    private static readonly ConcurrentDictionary<string, OutboxSql> Cache = new(StringComparer.Ordinal);

    internal static OutboxSql For(string schema) => Cache.GetOrAdd(schema, Build);

    internal static void EnsureValidSchema(string schema)
    {
        if (!SchemaName().IsMatch(schema))
        {
            throw new ArgumentException($"'{schema}' is not a valid schema name", nameof(schema));
        }
    }

    private static OutboxSql Build(string schema)
    {
        EnsureValidSchema(schema);

        var table = $"{schema}.{OutboxMessageConfiguration.TableName}";

        return new OutboxSql(
            $"""
            SELECT
                id AS {nameof(OutboxProcessor.PendingMessage.Id)},
                type AS {nameof(OutboxProcessor.PendingMessage.Type)},
                content AS {nameof(OutboxProcessor.PendingMessage.Content)}
            FROM {table}
            WHERE processed_on_utc IS NULL
              AND attempt_count < @MaxAttempts
            ORDER BY occurred_on_utc
            LIMIT @BatchSize
            FOR UPDATE SKIP LOCKED
            """,
            $"""
            UPDATE {table}
            SET processed_on_utc = @Now, error = NULL
            WHERE id = @Id
            """,
            $"""
            UPDATE {table}
            SET attempt_count = attempt_count + 1, error = @Error
            WHERE id = @Id
            """);
    }

    [GeneratedRegex("^[a-z][a-z_]*$")]
    private static partial Regex SchemaName();
}
