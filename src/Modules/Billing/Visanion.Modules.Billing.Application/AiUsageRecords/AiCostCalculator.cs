namespace Visanion.Modules.Billing.Application.AiUsageRecords;

internal static class AiCostCalculator
{
    internal static ModelPrice? FindPrice(IReadOnlyDictionary<string, ModelPrice> prices, string modelId) =>
        prices
            .Where(price => modelId.StartsWith(price.Key, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(price => price.Key.Length)
            .Select(price => price.Value)
            .FirstOrDefault();

    internal static long CostMicroUsd(
        ModelPrice price,
        int inputTokens,
        int outputTokens,
        int cacheReadTokens,
        int cacheWriteTokens) =>
        (long)Math.Round(
            (inputTokens * price.InputPerMillion)
            + (outputTokens * price.OutputPerMillion)
            + (cacheReadTokens * price.CacheReadPerMillion)
            + (cacheWriteTokens * price.CacheWritePerMillion),
            MidpointRounding.AwayFromZero);
}
