namespace Visanion.Modules.Interviews.Infrastructure.Speech;

using System.Text.Json.Nodes;
using Visanion.Common.Application.Ai;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;

internal static class GeminiLiveMessages
{
    internal const string InputAudioMimeType = "audio/pcm;rate=16000";

    internal static JsonObject Setup(LiveConsulSetup setup, SpeechOptions speech)
    {
        var generationConfig = new JsonObject
        {
            ["responseModalities"] = new JsonArray("AUDIO")
        };

        if (!string.IsNullOrWhiteSpace(speech.LiveVoice))
        {
            generationConfig["speechConfig"] = new JsonObject
            {
                ["voiceConfig"] = new JsonObject
                {
                    ["prebuiltVoiceConfig"] = new JsonObject { ["voiceName"] = speech.LiveVoice }
                }
            };
        }

        return new JsonObject
        {
            ["setup"] = new JsonObject
            {
                ["model"] = $"models/{speech.LiveModel}",
                ["generationConfig"] = generationConfig,
                ["systemInstruction"] = new JsonObject { ["parts"] = SystemParts(setup.SystemPrompt, speech.LiveDeliveryInstruction) },
                ["inputAudioTranscription"] = new JsonObject(),
                ["outputAudioTranscription"] = new JsonObject(),
                ["realtimeInputConfig"] = new JsonObject
                {
                    ["automaticActivityDetection"] = ActivityDetection(speech)
                },
                ["contextWindowCompression"] = new JsonObject { ["slidingWindow"] = new JsonObject() }
            }
        };
    }

    internal static JsonObject History(LiveConsulSetup setup) =>
        new()
        {
            ["clientContent"] = new JsonObject
            {
                ["turns"] = new JsonArray([.. setup.History.Select(message => (JsonNode)new JsonObject
                {
                    ["role"] = message.Role == ModelRole.User ? "user" : "model",
                    ["parts"] = Text(message.Text)
                })]),
                ["turnComplete"] = setup.ConsulSpeaksFirst
            }
        };

    internal static JsonObject Audio(ReadOnlySpan<byte> pcm) =>
        new()
        {
            ["realtimeInput"] = new JsonObject
            {
                ["audio"] = new JsonObject
                {
                    ["data"] = Convert.ToBase64String(pcm),
                    ["mimeType"] = InputAudioMimeType
                }
            }
        };

    private static JsonArray SystemParts(string systemPrompt, string deliveryInstruction)
    {
        var parts = Text(systemPrompt);

        if (!string.IsNullOrWhiteSpace(deliveryInstruction))
        {
            parts.Add(new JsonObject { ["text"] = deliveryInstruction });
        }

        return parts;
    }

    private static JsonObject ActivityDetection(SpeechOptions speech)
    {
        var detection = new JsonObject
        {
            ["silenceDurationMs"] = speech.LiveSilenceMilliseconds
        };

        if (!string.IsNullOrWhiteSpace(speech.LiveEndOfSpeechSensitivity))
        {
            detection["endOfSpeechSensitivity"] = speech.LiveEndOfSpeechSensitivity;
        }

        return detection;
    }

    private static JsonArray Text(string text) => new(new JsonObject { ["text"] = text });
}
