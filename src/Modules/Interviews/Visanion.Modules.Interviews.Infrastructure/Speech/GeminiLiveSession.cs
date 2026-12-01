namespace Visanion.Modules.Interviews.Infrastructure.Speech;

using System.Buffers;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;

internal sealed class GeminiLiveSession(ClientWebSocket socket, string model) : ILiveConsulSession
{
    private const int ReceiveBufferBytes = 64 * 1024;
    private const int MaxMessageBytes = 8 * 1024 * 1024;

    public Task SendAudioAsync(ReadOnlyMemory<byte> pcm, CancellationToken cancellationToken = default) =>
        socket.State == WebSocketState.Open
            ? SendAsync(socket, GeminiLiveMessages.Audio(pcm.Span), cancellationToken)
            : Task.CompletedTask;

    public async IAsyncEnumerable<LiveConsulEvent> ReadEventsAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        while (await ReceiveAsync(socket, cancellationToken) is { } message)
        {
            using (message)
            {
                if (GeminiLiveEvents.IsGoAway(message.RootElement))
                {
                    yield break;
                }

                foreach (var liveEvent in GeminiLiveEvents.Read(message.RootElement, model))
                {
                    yield return liveEvent;
                }
            }
        }
    }

    public Task DeclineConclusionAsync(string callId, CancellationToken cancellationToken = default) =>
        socket.State == WebSocketState.Open
            ? SendAsync(socket, GeminiLiveMessages.ConclusionDeclined(callId), cancellationToken)
            : Task.CompletedTask;

    public Task AcknowledgeWarningAsync(
        string callId,
        int warningsLeft,
        bool replyAlreadySpoken,
        CancellationToken cancellationToken = default) =>
        socket.State == WebSocketState.Open
            ? SendAsync(socket, GeminiLiveMessages.WarningAcknowledged(callId, warningsLeft, replyAlreadySpoken), cancellationToken)
            : Task.CompletedTask;

    public async ValueTask DisposeAsync()
    {
        if (socket.State == WebSocketState.Open)
        {
            try
            {
                using var closing = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, null, closing.Token);
            }
            catch (Exception exception) when (exception is WebSocketException or OperationCanceledException)
            {
                socket.Abort();
            }
        }

        socket.Dispose();
    }

    internal static async Task SendAsync(ClientWebSocket socket, JsonObject message, CancellationToken cancellationToken) =>
        await socket.SendAsync(
            JsonSerializer.SerializeToUtf8Bytes(message),
            WebSocketMessageType.Text,
            endOfMessage: true,
            cancellationToken);

    internal static async Task<JsonDocument?> ReceiveAsync(ClientWebSocket socket, CancellationToken cancellationToken)
    {
        var message = new ArrayBufferWriter<byte>();

        try
        {
            while (true)
            {
                var result = await socket.ReceiveAsync(message.GetMemory(ReceiveBufferBytes), cancellationToken);
                if (result.MessageType == WebSocketMessageType.Close || message.WrittenCount + result.Count > MaxMessageBytes)
                {
                    return null;
                }

                message.Advance(result.Count);

                if (result.EndOfMessage)
                {
                    return JsonDocument.Parse(message.WrittenMemory);
                }
            }
        }
        catch (Exception exception) when (exception is WebSocketException or JsonException)
        {
            return null;
        }
    }
}
