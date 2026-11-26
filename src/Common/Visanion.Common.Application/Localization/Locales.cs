namespace Visanion.Common.Application.Localization;

public static class Locales
{
    public const string Uzbek = "uz";
    public const string Russian = "ru";
    public const string English = "en";

    public const string Default = English;

    public static readonly IReadOnlyCollection<string> All = [Uzbek, Russian, English];
}
