namespace Visanion.Modules.Interviews.Presentation.Interviews.Live;

using System.Net.WebSockets;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.FeedbackReports.DiscussMyFeedback;

internal sealed class WebSocketFeedbackDiscussionChannel(WebSocket socket) : WebSocketLiveChannel(socket), IFeedbackDiscussionChannel
{
    public Task SendEventAsync(FeedbackDiscussionEvent discussionEvent, CancellationToken cancellationToken = default) =>
        SendJsonAsync(discussionEvent, cancellationToken);
}
