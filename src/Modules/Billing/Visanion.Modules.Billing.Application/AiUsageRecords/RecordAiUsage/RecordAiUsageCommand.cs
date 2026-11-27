namespace Visanion.Modules.Billing.Application.AiUsageRecords.RecordAiUsage;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Abstractions.Data;
using Visanion.Modules.Billing.Domain.AiUsageRecords;

public sealed record RecordAiUsageCommand : ICommand
{
    public Guid UsageId { get; init; }
    public Guid UserId { get; init; }
    public string SourceModule { get; init; } = string.Empty;
    public Guid SourceId { get; init; }
    public string Purpose { get; init; } = string.Empty;
    public string ModelId { get; init; } = string.Empty;
    public int InputTokens { get; init; }
    public int OutputTokens { get; init; }
    public int CacheReadTokens { get; init; }
    public int CacheWriteTokens { get; init; }
    public DateTime OccurredOnUtc { get; init; }
}

internal sealed partial class RecordAiUsageCommandHandler(
    IUnitOfWork unitOfWork,
    IAiUsageRecordRepository repository,
    IOptions<BillingOptions> options,
    ILogger<RecordAiUsageCommandHandler> logger) : ICommandHandler<RecordAiUsageCommand>
{
    public async Task<Result> Handle(RecordAiUsageCommand request, CancellationToken cancellationToken)
    {
        if (await repository.ExistsAsync(request.UsageId, cancellationToken))
        {
            return Result.Success();
        }

        var record = AiUsageRecord.Create(
            request.UsageId,
            request.UserId,
            request.SourceModule,
            request.SourceId,
            request.Purpose,
            request.OccurredOnUtc);

        record.CountTokens(
            request.ModelId,
            request.InputTokens,
            request.OutputTokens,
            request.CacheReadTokens,
            request.CacheWriteTokens,
            Cost(request));

        repository.Insert(record);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private long Cost(RecordAiUsageCommand request)
    {
        var price = AiCostCalculator.FindPrice(options.Value.ModelPrices, request.ModelId);
        if (price is null)
        {
            LogUnpricedModel(request.ModelId);
            return 0;
        }

        return AiCostCalculator.CostMicroUsd(
            price,
            request.InputTokens,
            request.OutputTokens,
            request.CacheReadTokens,
            request.CacheWriteTokens);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "No price is configured for model {ModelId}; its usage is recorded at zero cost")]
    private partial void LogUnpricedModel(string modelId);
}
