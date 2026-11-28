namespace Visanion.Common.Application.Data;

public static class LikePatterns
{
    private const char EscapeCharacter = '\\';
    private const char AnyCharacters = '%';
    private const char OneCharacter = '_';

    public static string? Contains(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        return $"{AnyCharacters}{Escape(text.Trim())}{AnyCharacters}";
    }

    private static string Escape(string text) =>
        text
            .Replace(EscapeCharacter.ToString(), $"{EscapeCharacter}{EscapeCharacter}", StringComparison.Ordinal)
            .Replace(AnyCharacters.ToString(), $"{EscapeCharacter}{AnyCharacters}", StringComparison.Ordinal)
            .Replace(OneCharacter.ToString(), $"{EscapeCharacter}{OneCharacter}", StringComparison.Ordinal);
}
