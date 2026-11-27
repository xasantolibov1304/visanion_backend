namespace Visanion.Modules.Interviews.Application.Abstractions.Speech;

using Visanion.Modules.Interviews.Application.Interviews.RunLiveInterview;

public interface ILiveInterviewChannel
{
    IAsyncEnumerable<byte[]> ReadApplicantAudioAsync(CancellationToken cancellationToken = default);

    Task SendConsulAudioAsync(byte[] pcm, CancellationToken cancellationToken = default);

    Task SendEventAsync(LiveInterviewEvent liveEvent, CancellationToken cancellationToken = default);
}
