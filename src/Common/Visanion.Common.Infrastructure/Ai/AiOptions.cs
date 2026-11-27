namespace Visanion.Common.Infrastructure.Ai;

public sealed class AiOptions
{
    public const string SectionName = "Ai";

    public string Provider { get; init; } = string.Empty;

    public int TimeoutSeconds { get; init; } = 60;

    public AiProviderOptions Anthropic { get; init; } = new();

    public AiProviderOptions Gemini { get; init; } = new();
}
