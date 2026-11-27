namespace Visanion.Common.Tests.Infrastructure.Ai;

using Visanion.Common.Infrastructure.Ai;

public class AiProviderSelectorTests
{
    private static readonly AiProviderOptions WithKey = new() { ApiKey = "key" };

    [Fact]
    public void Select_WhenOnlyGeminiHasAKey_ChoosesGemini() =>
        Assert.Equal(AiProvider.Gemini, AiProviderSelector.Select(new AiOptions { Gemini = WithKey }));

    [Fact]
    public void Select_WhenBothHaveKeys_PrefersAnthropic() =>
        Assert.Equal(AiProvider.Anthropic, AiProviderSelector.Select(new AiOptions { Anthropic = WithKey, Gemini = WithKey }));

    [Fact]
    public void Select_WhenAProviderIsNamed_UsesIt() =>
        Assert.Equal(
            AiProvider.Gemini,
            AiProviderSelector.Select(new AiOptions { Provider = "gemini", Anthropic = WithKey, Gemini = WithKey }));

    [Fact]
    public void Select_WhenNoKeyIsConfigured_ChoosesNothing() =>
        Assert.Null(AiProviderSelector.Select(new AiOptions()));

    [Fact]
    public void Select_WhenTheNamedProviderHasNoKey_Throws() =>
        Assert.Throws<InvalidOperationException>(() =>
            AiProviderSelector.Select(new AiOptions { Provider = "Anthropic", Gemini = WithKey }));
}
