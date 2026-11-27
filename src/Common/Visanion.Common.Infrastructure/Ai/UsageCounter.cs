namespace Visanion.Common.Infrastructure.Ai;

using Visanion.Common.Application.Ai;

internal sealed class UsageCounter(string modelId)
{
    public string ModelId { get; set; } = modelId;

    public int InputTokens { get; set; }

    public int OutputTokens { get; set; }

    public int CacheReadTokens { get; set; }

    public int CacheWriteTokens { get; set; }

    public ModelUsage ToUsage() => new(ModelId, InputTokens, OutputTokens, CacheReadTokens, CacheWriteTokens);
}
