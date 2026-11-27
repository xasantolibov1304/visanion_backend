namespace Visanion.Common.Infrastructure.Ai;

internal readonly record struct ProviderEvent(string? Text, bool Failed, bool Ended)
{
    public static readonly ProviderEvent None = new(null, false, false);
    public static readonly ProviderEvent Failure = new(null, true, false);
    public static readonly ProviderEvent End = new(null, false, true);

    public static ProviderEvent Delta(string? text) => new(text, false, false);
}
