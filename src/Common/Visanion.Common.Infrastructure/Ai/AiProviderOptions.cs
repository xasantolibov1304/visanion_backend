namespace Visanion.Common.Infrastructure.Ai;

using Visanion.Common.Application.Ai;

public sealed class AiProviderOptions
{
    public string ApiKey { get; init; } = string.Empty;

    public string BaseUrl { get; init; } = string.Empty;

    public AiModelOptions Models { get; init; } = new();

    public int ReasoningTokenAllowance { get; init; }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey);

    public string ModelFor(ModelTier tier) => tier == ModelTier.Strong ? Models.Strong : Models.Fast;
}

public sealed class AiModelOptions
{
    public string Fast { get; init; } = string.Empty;

    public string Strong { get; init; } = string.Empty;
}
