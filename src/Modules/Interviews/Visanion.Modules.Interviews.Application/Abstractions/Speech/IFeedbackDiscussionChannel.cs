namespace Visanion.Modules.Interviews.Application.Abstractions.Speech;

using Visanion.Modules.Interviews.Application.FeedbackReports.DiscussMyFeedback;

public interface IFeedbackDiscussionChannel
{
    IAsyncEnumerable<byte[]> ReadApplicantAudioAsync(CancellationToken cancellationToken = default);

    Task SendConsulAudioAsync(byte[] pcm, CancellationToken cancellationToken = default);

    Task SendEventAsync(FeedbackDiscussionEvent discussionEvent, CancellationToken cancellationToken = default);
}
