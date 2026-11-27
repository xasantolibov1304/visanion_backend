namespace Visanion.Common.Infrastructure.Ai;

internal sealed class SseStream(HttpResponseMessage response, StreamReader reader) : IAsyncDisposable
{
    private const string DataPrefix = "data:";

    public async Task<SseRead> ReadAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (await reader.ReadLineAsync(cancellationToken) is { } line)
            {
                if (line.StartsWith(DataPrefix, StringComparison.Ordinal))
                {
                    return SseRead.Data(line[DataPrefix.Length..].Trim());
                }
            }

            return SseRead.End;
        }
        catch (Exception exception) when (exception is IOException or HttpRequestException)
        {
            return SseRead.Broken;
        }
    }

    public ValueTask DisposeAsync()
    {
        reader.Dispose();
        response.Dispose();
        return ValueTask.CompletedTask;
    }
}

internal readonly record struct SseRead(string? Payload, bool IsBroken)
{
    public static readonly SseRead End = new(null, false);
    public static readonly SseRead Broken = new(null, true);

    public static SseRead Data(string payload) => new(payload, false);
}
