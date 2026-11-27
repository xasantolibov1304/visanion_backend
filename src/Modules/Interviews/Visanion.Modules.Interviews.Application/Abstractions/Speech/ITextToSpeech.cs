namespace Visanion.Modules.Interviews.Application.Abstractions.Speech;

using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;

public interface ITextToSpeech
{
    Task<Result<SynthesizedSpeech>> SynthesizeAsync(
        string text,
        string language,
        CancellationToken cancellationToken = default);
}

public sealed record SynthesizedSpeech(byte[] Content, string ContentType, ModelUsage Usage);
