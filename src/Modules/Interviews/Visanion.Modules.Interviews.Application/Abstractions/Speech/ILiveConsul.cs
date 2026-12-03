namespace Visanion.Modules.Interviews.Application.Abstractions.Speech;

using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Domain.Interviews;

public interface ILiveConsul
{
    Task<Result<ILiveConsulSession>> ConnectAsync(LiveConsulSetup setup, CancellationToken cancellationToken = default);
}

public interface ILiveConsulSession : IAsyncDisposable
{
    Task SendAudioAsync(ReadOnlyMemory<byte> pcm, CancellationToken cancellationToken = default);

    IAsyncEnumerable<LiveConsulEvent> ReadEventsAsync(CancellationToken cancellationToken = default);

    Task DeclineConclusionAsync(string callId, CancellationToken cancellationToken = default);

    Task AcknowledgeWarningAsync(
        string callId,
        int warningsLeft,
        bool replyAlreadySpoken,
        CancellationToken cancellationToken = default);
}

public sealed record LiveConsulSetup(
    string SystemPrompt,
    IReadOnlyList<ModelMessage> History,
    bool ConsulSpeaksFirst,
    LiveSessionKind Kind = LiveSessionKind.Interview);

public enum LiveSessionKind
{
    Interview = 1,
    FeedbackDiscussion = 2
}

public sealed record LiveConsulEvent(
    LiveConsulEventKind Kind,
    string? Text = null,
    byte[]? Audio = null,
    ModelUsage? Usage = null,
    string? CallId = null,
    ConductViolation? Violation = null)
{
    public static LiveConsulEvent ConsulAudio(byte[] audio) => new(LiveConsulEventKind.ConsulAudio, Audio: audio);

    public static LiveConsulEvent ConsulText(string text) => new(LiveConsulEventKind.ConsulText, text);

    public static LiveConsulEvent ApplicantText(string text) => new(LiveConsulEventKind.ApplicantText, text);

    public static LiveConsulEvent Interrupted() => new(LiveConsulEventKind.Interrupted);

    public static LiveConsulEvent ConsulTurnEnded() => new(LiveConsulEventKind.ConsulTurnEnded);

    public static LiveConsulEvent UsageReported(ModelUsage usage) => new(LiveConsulEventKind.Usage, Usage: usage);

    public static LiveConsulEvent ConclusionRequested(string callId) =>
        new(LiveConsulEventKind.ConclusionRequested, CallId: callId);

    public static LiveConsulEvent ConductFlagged(string callId, ConductViolation violation) =>
        new(LiveConsulEventKind.ConductFlagged, CallId: callId, Violation: violation);
}

public enum LiveConsulEventKind
{
    ConsulAudio = 1,
    ConsulText = 2,
    ApplicantText = 3,
    Interrupted = 4,
    ConsulTurnEnded = 5,
    Usage = 6,
    ConclusionRequested = 7,
    ConductFlagged = 8
}
