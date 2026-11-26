namespace Visanion.Common.Infrastructure.Outbox;

using System.Data.Common;
using Dapper;
using Hangfire;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;
using Visanion.Common.Application.Clock;
using Visanion.Common.Domain;
using Visanion.Common.Infrastructure.EventBus;

internal sealed partial class OutboxProcessor(
    NpgsqlDataSource dataSource,
    IntegrationEventDispatcher dispatcher,
    IDateTimeProvider dateTimeProvider,
    IOptions<OutboxOptions> options,
    ILogger<OutboxProcessor> logger)
{
    internal const string UnknownEventTypeCode = "Outbox.UnknownEventType";

    [AutomaticRetry(Attempts = 0)]
    public async Task ProcessAsync(string schema, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        var messages = await ReadBatchAsync(connection, transaction, schema, cancellationToken);

        foreach (var message in messages)
        {
            var outcome = await DispatchAsync(message, cancellationToken);

            await RecordOutcomeAsync(connection, transaction, schema, message.Id, outcome, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        if (messages.Count > 0)
        {
            LogBatchProcessed(schema, messages.Count);
        }
    }

    private async Task<string?> DispatchAsync(PendingMessage message, CancellationToken cancellationToken)
    {
        var eventType = IntegrationEventSerializer.ResolveType(message.Type);
        if (eventType is null)
        {
            LogUnknownEventType(message.Id);
            return UnknownEventTypeCode;
        }

        try
        {
            var integrationEvent = IntegrationEventSerializer.Deserialize(message.Content, eventType);

            Result result = await dispatcher.DispatchAsync(integrationEvent, cancellationToken);
            if (result.IsFailure)
            {
                LogHandlerFailed(message.Id, eventType.Name, result.Error.Code);
                return result.Error.Code;
            }

            return null;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogHandlerException(exception, message.Id, eventType.Name);
            return exception.GetType().Name;
        }
    }

    private async Task<List<PendingMessage>> ReadBatchAsync(
        DbConnection connection,
        DbTransaction transaction,
        string schema,
        CancellationToken cancellationToken)
    {
        var messages = await connection.QueryAsync<PendingMessage>(new CommandDefinition(
            OutboxSql.For(schema).SelectPending,
            new { options.Value.MaxAttempts, options.Value.BatchSize },
            transaction,
            cancellationToken: cancellationToken));

        return messages.AsList();
    }

    private async Task RecordOutcomeAsync(
        DbConnection connection,
        DbTransaction transaction,
        string schema,
        Guid messageId,
        string? errorCode,
        CancellationToken cancellationToken)
    {
        var sql = OutboxSql.For(schema);

        await connection.ExecuteAsync(new CommandDefinition(
            errorCode is null ? sql.MarkProcessed : sql.MarkFailed,
            new { Id = messageId, Now = dateTimeProvider.UtcNow, Error = errorCode },
            transaction,
            cancellationToken: cancellationToken));
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Processed {MessageCount} outbox messages in {Schema}")]
    private partial void LogBatchProcessed(string schema, int messageCount);

    [LoggerMessage(Level = LogLevel.Error, Message = "Outbox message {MessageId} has an unknown event type")]
    private partial void LogUnknownEventType(Guid messageId);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Handler for outbox message {MessageId} ({EventType}) failed with {ErrorCode}")]
    private partial void LogHandlerFailed(Guid messageId, string eventType, string errorCode);

    [LoggerMessage(Level = LogLevel.Error, Message = "Handler for outbox message {MessageId} ({EventType}) threw")]
    private partial void LogHandlerException(Exception exception, Guid messageId, string eventType);

    internal sealed record PendingMessage(Guid Id, string Type, string Content);
}
