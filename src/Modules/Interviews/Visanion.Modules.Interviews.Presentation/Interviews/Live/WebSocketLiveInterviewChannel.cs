namespace Visanion.Modules.Interviews.Presentation.Interviews.Live;

using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Interviews.RunLiveInterview;

internal sealed class WebSocketLiveInterviewChannel(WebSocket socket) : ILiveInterviewChannel
{
    private const int MaxAudioChunkBytes = 64 * 1024;

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async IAsyncEnumerable<byte[]> ReadApplicantAudioAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var buffer = new byte[MaxAudioChunkBytes];

        while (await ReceiveAudioAsync(buffer, cancellationToken) is { } chunk)
        {
            yield return chunk;
        }
    }

    public Task SendConsulAudioAsync(byte[] pcm, CancellationToken cancellationToken = default) =>
        SendAsync(pcm, WebSocketMessageType.Binary, cancellationToken);

    public Task SendEventAsync(LiveInterviewEvent liveEvent, CancellationToken cancellationToken = default) =>
        SendAsync(JsonSerializer.SerializeToUtf8Bytes(liveEvent, SerializerOptions), WebSocketMessageType.Text, cancellationToken);

    public async Task CloseAsync(CancellationToken cancellationToken = default)
    {
        if (socket.State is WebSocketState.Open or WebSocketState.CloseReceived)
        {
            try
            {
                await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, null, cancellationToken);
            }
            catch (WebSocketException)
            {
                socket.Abort();
            }
        }
    }

    private async Task<byte[]?> ReceiveAudioAsync(byte[] buffer, CancellationToken cancellationToken)
    {
        try
        {
            while (socket.State == WebSocketState.Open)
            {
                var result = await socket.ReceiveAsync(buffer, cancellationToken);
                if (result.MessageType == WebSocketMessageType.Close || !result.EndOfMessage)
                {
                    return null;
                }

                if (result.MessageType == WebSocketMessageType.Binary && result.Count > 0)
                {
                    return buffer[..result.Count];
                }
            }
        }
        catch (WebSocketException)
        {
            return null;
        }

        return null;
    }

    private async Task SendAsync(byte[] payload, WebSocketMessageType messageType, CancellationToken cancellationToken)
    {
        if (socket.State != WebSocketState.Open)
        {
            return;
        }

        try
        {
            await socket.SendAsync(payload, messageType, endOfMessage: true, cancellationToken);
        }
        catch (WebSocketException)
        {
            socket.Abort();
        }
    }
}
