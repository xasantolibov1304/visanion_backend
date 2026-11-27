namespace Visanion.Common.Infrastructure.Ai;

internal static class AiProviderSelector
{
    internal static AiProvider? Select(AiOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Provider))
        {
            return FirstConfigured(options);
        }

        if (!Enum.TryParse<AiProvider>(options.Provider, ignoreCase: true, out var provider))
        {
            throw new InvalidOperationException($"Ai:Provider '{options.Provider}' is not supported; use Anthropic or Gemini");
        }

        if (!OptionsFor(options, provider).IsConfigured)
        {
            throw new InvalidOperationException($"Ai:Provider is {provider} but Ai:{provider}:ApiKey is not configured");
        }

        return provider;
    }

    internal static AiProviderOptions OptionsFor(AiOptions options, AiProvider provider) =>
        provider == AiProvider.Anthropic ? options.Anthropic : options.Gemini;

    private static AiProvider? FirstConfigured(AiOptions options)
    {
        if (options.Anthropic.IsConfigured)
        {
            return AiProvider.Anthropic;
        }

        return options.Gemini.IsConfigured ? AiProvider.Gemini : null;
    }
}
