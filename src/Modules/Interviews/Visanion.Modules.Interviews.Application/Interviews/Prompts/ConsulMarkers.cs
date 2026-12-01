namespace Visanion.Modules.Interviews.Application.Interviews.Prompts;

using System.Text.Json;
using System.Text.RegularExpressions;
using Visanion.Modules.Interviews.Domain.Interviews;

public static partial class ConsulMarkers
{
    internal const string Closing = "<interview_complete />";

    private const string ClosingTag = "interview_complete";
    private const string TerminationTag = "interview_terminated";
    private const string WarningTag = "warning";
    private const string TagGroup = "tag";
    private const string ReasonGroup = "reason";

    private static readonly string[] Tags = [ClosingTag, TerminationTag, WarningTag];

    public static string Name(ConductViolation violation) =>
        JsonNamingPolicy.SnakeCaseLower.ConvertName(violation.ToString());

    public static ConductViolation? Parse(string? name) =>
        Enum.GetValues<ConductViolation>()
            .Select(violation => (ConductViolation?)violation)
            .FirstOrDefault(violation => Name(violation!.Value) == name);

    internal static string Warning(ConductViolation violation) => $"<{WarningTag} {ReasonGroup}=\"{Name(violation)}\" />";

    internal static string WithWarning(ConductViolation? warning, string text) =>
        warning is { } violation ? $"{Warning(violation)}{text}" : text;

    internal static string Strip(string text) => Marker().Replace(text, string.Empty);

    internal static bool IsClosing(string text) =>
        Marker().Matches(text).Any(match => match.Groups[TagGroup].Value == ClosingTag);

    internal static ConductViolation? FindViolation(string text) =>
        Marker().Matches(text)
            .Where(match => match.Groups[TagGroup].Value != ClosingTag)
            .Select(match => Parse(match.Groups[ReasonGroup].Value))
            .FirstOrDefault(violation => violation is not null);

    internal static int PartialMarkerLength(string text)
    {
        var start = text.LastIndexOf('<');
        if (start < 0 || text.IndexOf('>', start) >= 0)
        {
            return 0;
        }

        var tail = text[(start + 1)..];
        var nameEnd = tail.IndexOfAny([' ', '/']);

        var couldBeMarker = nameEnd < 0
            ? Tags.Any(tag => tag.StartsWith(tail, StringComparison.Ordinal))
            : Tags.Contains(tail[..nameEnd]);

        return couldBeMarker ? text.Length - start : 0;
    }

    [GeneratedRegex("""<(?<tag>interview_complete|interview_terminated|warning)(?:\s+reason="(?<reason>[a-z_]*)")?\s*/>""")]
    private static partial Regex Marker();
}
