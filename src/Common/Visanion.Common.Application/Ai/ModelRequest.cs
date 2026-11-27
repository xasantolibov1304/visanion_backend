namespace Visanion.Common.Application.Ai;

public sealed record ModelRequest(
    ModelTier Tier,
    string SystemPrompt,
    IReadOnlyList<ModelMessage> Messages,
    int MaxOutputTokens,
    string? OutputJsonSchema = null);
