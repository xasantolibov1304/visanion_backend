namespace Visanion.Common.Tests.Infrastructure.Logging;

using System.Globalization;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Visanion.Common.Infrastructure.Logging;

public class SensitiveQueryRedactionEnricherTests
{
    private const string AccessToken = "eyJhbGciOiJSUzI1NiJ9.payload.signature";
    private const string Ticket = "Zq8v1d4R_secret-ticket";

    [Fact]
    public void Enrich_RedactsTheAccessTokenAndTicketInTheLoggedQueryString()
    {
        var events = Log(logger => logger.Information(
            "Request starting {Method} {Path}{QueryString}",
            "GET",
            "/interviews/1/live",
            $"?access_token={AccessToken}&lang=en&ticket={Ticket}"));

        var rendered = Assert.Single(events).RenderMessage(CultureInfo.InvariantCulture);

        Assert.DoesNotContain(AccessToken, rendered, StringComparison.Ordinal);
        Assert.DoesNotContain(Ticket, rendered, StringComparison.Ordinal);
        Assert.Contains($"access_token={SensitiveQueryRedactionEnricher.Redacted}", rendered, StringComparison.Ordinal);
        Assert.Contains($"ticket={SensitiveQueryRedactionEnricher.Redacted}", rendered, StringComparison.Ordinal);
        Assert.Contains("lang=en", rendered, StringComparison.Ordinal);
    }

    [Fact]
    public void Enrich_RedactsAUriProperty()
    {
        var events = Log(logger => logger.Warning(
            "Socket request to {RequestUri} failed",
            new Uri($"https://api.visanion.test/interviews/1/feedback/discussion?ticket={Ticket}")));

        Assert.DoesNotContain(Ticket, Assert.Single(events).RenderMessage(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    [Fact]
    public void Enrich_RedactsPropertiesAddedFromTheLogContext()
    {
        var events = Log(logger => logger
            .ForContext("RequestQuery", $"?TICKET={Ticket}")
            .Information("Handled"));

        var property = Assert.Single(events).Properties["RequestQuery"].ToString();
        Assert.DoesNotContain(Ticket, property, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("?tickets=keep")]
    [InlineData("?my_ticket=keep")]
    [InlineData("/interviews/ticket=keep")]
    public void Redact_LeavesOtherParametersAlone(string text)
    {
        Assert.Equal(text, SensitiveQueryRedactionEnricher.Redact(text));
    }

    private static List<LogEvent> Log(Action<ILogger> write)
    {
        var sink = new CollectingSink();

        using (var logger = new LoggerConfiguration()
                   .Enrich.With<SensitiveQueryRedactionEnricher>()
                   .WriteTo.Sink(sink)
                   .CreateLogger())
        {
            write(logger);
        }

        return sink.Events;
    }

    private sealed class CollectingSink : ILogEventSink
    {
        public List<LogEvent> Events { get; } = [];

        public void Emit(LogEvent logEvent) => Events.Add(logEvent);
    }
}
