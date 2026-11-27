namespace Visanion.Modules.Interviews.Infrastructure.Speech;

using System.Text.Json.Nodes;
using Microsoft.Extensions.Options;
using Visanion.Common.Domain;
using Visanion.Common.Infrastructure.Ai;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;

internal sealed class GeminiSpeechToText(
    GeminiSpeechClient client,
    IOptions<SpeechOptions> options,
    IOptions<AiOptions> aiOptions) : ISpeechToText
{
    private const string LanguagePlaceholder = "{{language}}";

    public async Task<Result<Transcript>> TranscribeAsync(
        SpeechAudio audio,
        string language,
        CancellationToken cancellationToken = default)
    {
        var speech = options.Value;

        var body = new JsonObject
        {
            ["contents"] = new JsonArray(new JsonObject
            {
                ["role"] = "user",
                ["parts"] = new JsonArray(
                    new JsonObject
                    {
                        ["text"] = speech.TranscriptionInstruction.Replace(LanguagePlaceholder, language, StringComparison.Ordinal)
                    },
                    new JsonObject
                    {
                        ["inlineData"] = new JsonObject
                        {
                            ["mimeType"] = audio.ContentType.Split(';', 2)[0].Trim(),
                            ["data"] = Convert.ToBase64String(audio.Content)
                        }
                    })
            }),
            ["generationConfig"] = new JsonObject
            {
                ["maxOutputTokens"] = speech.TranscriptionMaxOutputTokens + aiOptions.Value.Gemini.ReasoningTokenAllowance
            }
        };

        var reply = await client.GenerateAsync(speech.TranscriptionModel, body, cancellationToken);

        return reply.IsSuccess
            ? new Transcript(reply.Data.Text, reply.Data.Usage)
            : Result.Failure<Transcript>(reply.Error);
    }
}
