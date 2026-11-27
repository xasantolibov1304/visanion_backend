namespace Visanion.Modules.Interviews.Application.Abstractions.Speech;

using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;

public interface ISpeechToText
{
    Task<Result<Transcript>> TranscribeAsync(
        SpeechAudio audio,
        string language,
        CancellationToken cancellationToken = default);
}

public sealed record SpeechAudio(byte[] Content, string ContentType);

public sealed record Transcript(string Text, ModelUsage Usage);
