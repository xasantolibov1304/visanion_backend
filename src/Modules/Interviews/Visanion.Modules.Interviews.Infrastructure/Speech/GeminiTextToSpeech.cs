namespace Visanion.Modules.Interviews.Infrastructure.Speech;

using System.Text.Json.Nodes;
using Microsoft.Extensions.Options;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed class GeminiTextToSpeech(GeminiSpeechClient client, IOptions<SpeechOptions> options) : ITextToSpeech
{
    public async Task<Result<SynthesizedSpeech>> SynthesizeAsync(
        string text,
        string language,
        CancellationToken cancellationToken = default)
    {
        var speech = options.Value;

        var body = new JsonObject
        {
            ["contents"] = new JsonArray(new JsonObject
            {
                ["role"] = "user",
                ["parts"] = new JsonArray(new JsonObject { ["text"] = text })
            }),
            ["generationConfig"] = new JsonObject
            {
                ["responseModalities"] = new JsonArray("AUDIO"),
                ["speechConfig"] = new JsonObject
                {
                    ["voiceConfig"] = new JsonObject
                    {
                        ["prebuiltVoiceConfig"] = new JsonObject { ["voiceName"] = speech.Voice }
                    }
                }
            }
        };

        var reply = await client.GenerateAsync(speech.SpeechModel, body, cancellationToken);
        if (reply.IsFailure)
        {
            return Result.Failure<SynthesizedSpeech>(reply.Error);
        }

        if (reply.Data.Audio is not { Length: > 0 } pcm)
        {
            return Result.Failure<SynthesizedSpeech>(InterviewErrors.SpeechUnavailable);
        }

        return new SynthesizedSpeech(WavFile.FromPcm(pcm, reply.Data.AudioMimeType), WavFile.ContentType, reply.Data.Usage);
    }
}
