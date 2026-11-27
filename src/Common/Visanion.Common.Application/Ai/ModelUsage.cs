namespace Visanion.Common.Application.Ai;

public sealed record ModelUsage(
    string ModelId,
    int InputTokens,
    int OutputTokens,
    int CacheReadTokens,
    int CacheWriteTokens);
