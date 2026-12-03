namespace Visanion.Common.Infrastructure.Logging;

using System.Text.RegularExpressions;
using Serilog.Core;
using Serilog.Events;
using Visanion.Common.Infrastructure.Authentication;

public sealed class SensitiveQueryRedactionEnricher : ILogEventEnricher
{
    public const string Redacted = "[REDACTED]";

    private static readonly string[] SensitiveParameters =
    [
        WebSocketAccessToken.QueryParameter,
        SocketTicketAuthentication.QueryParameter
    ];

    private static readonly Regex SensitiveValue = new(
        $@"(?<=(?:^|[?&;])(?:{string.Join('|', SensitiveParameters.Select(Regex.Escape))})=)[^&#;\s""']+",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled,
        TimeSpan.FromMilliseconds(100));

    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        List<(string Name, string Text)> redacted =
        [
            .. logEvent.Properties
                .Select(property => (Name: property.Key, Text: TextOf(property.Value)))
                .Where(property => property.Text is not null && SensitiveValue.IsMatch(property.Text))
                .Select(property => (property.Name, property.Text!))
        ];

        foreach (var (name, text) in redacted)
        {
            logEvent.AddOrUpdateProperty(new LogEventProperty(name, new ScalarValue(Redact(text))));
        }
    }

    private static string? TextOf(LogEventPropertyValue value) =>
        value switch
        {
            ScalarValue { Value: string text } => text,
            ScalarValue { Value: Uri uri } => uri.ToString(),
            _ => null
        };

    public static string Redact(string text) => SensitiveValue.Replace(text, Redacted);
}
