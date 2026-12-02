namespace Visanion.Modules.Interviews.Presentation.Interviews.Live;

using System.Net.WebSockets;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Interviews.RunLiveInterview;

internal sealed class WebSocketLiveInterviewChannel(WebSocket socket) : WebSocketLiveChannel(socket), ILiveInterviewChannel
{
    public Task SendEventAsync(LiveInterviewEvent liveEvent, CancellationToken cancellationToken = default) =>
        SendJsonAsync(liveEvent, cancellationToken);
}
