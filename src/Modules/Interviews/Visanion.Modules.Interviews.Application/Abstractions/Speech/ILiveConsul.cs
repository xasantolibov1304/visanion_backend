namespace Visanion.Modules.Interviews.Application.Abstractions.Speech;

using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;

public interface ILiveConsul
{
    Task<Result<ILiveConsulSession>> ConnectAsync(LiveConsulSetup setup, CancellationToken cancellationToken = default);
}

public interface ILiveConsulSession : IAsyncDisposable
{
    Task SendAudioAsync(ReadOnlyMemory<byte> pcm, CancellationToken cancellationToken = default);

    IAsyncEnumerable<LiveConsulEvent> ReadEventsAsync(CancellationToken cancellationToken = default);
}

public sealed record LiveConsulSetup(string SystemPrompt, IReadOnlyList<ModelMessage> History, bool ConsulSpeaksFirst);

public sealed record LiveConsulEvent(
    LiveConsulEventKind Kind,
    string? Text = null,
    byte[]? Audio = null,
    ModelUsage? Usage = null)
{
    public static LiveConsulEvent ConsulAudio(byte[] audio) => new(LiveConsulEventKind.ConsulAudio, Audio: audio);

    public static LiveConsulEvent ConsulText(string text) => new(LiveConsulEventKind.ConsulText, text);

    public static LiveConsulEvent ApplicantText(string text) => new(LiveConsulEventKind.ApplicantText, text);

    public static LiveConsulEvent Interrupted() => new(LiveConsulEventKind.Interrupted);

    public static LiveConsulEvent ConsulTurnEnded() => new(LiveConsulEventKind.ConsulTurnEnded);

    public static LiveConsulEvent UsageReported(ModelUsage usage) => new(LiveConsulEventKind.Usage, Usage: usage);
}

public enum LiveConsulEventKind
{
    ConsulAudio = 1,
    ConsulText = 2,
    ApplicantText = 3,
    Interrupted = 4,
    ConsulTurnEnded = 5,
    Usage = 6
}
