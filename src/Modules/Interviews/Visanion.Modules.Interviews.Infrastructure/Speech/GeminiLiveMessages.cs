namespace Visanion.Modules.Interviews.Infrastructure.Speech;

using System.Text.Json.Nodes;
using Visanion.Common.Application.Ai;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.Interviews;

internal static class GeminiLiveMessages
{
    internal const string InputAudioMimeType = "audio/pcm;rate=16000";
    internal const string ConclusionTool = "end_interview";
    internal const string ConclusionDeclinedReason = "minimum_questions_not_reached";
    internal const string ConductTool = "flag_conduct";
    internal const string ViolationArgument = "violation";
    internal const string WaitForApplicantStep = "stay_silent_and_wait_for_the_applicant";
    internal const string SpeakWarningStep = "say_the_warning_and_repeat_the_question";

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

        var session = new JsonObject
        {
            ["model"] = $"models/{speech.LiveModel}",
            ["generationConfig"] = generationConfig,
            ["systemInstruction"] = new JsonObject
            {
                ["parts"] = SystemParts(setup.SystemPrompt, SessionInstructions(setup.Kind, speech))
            },
            ["inputAudioTranscription"] = new JsonObject(),
            ["outputAudioTranscription"] = new JsonObject(),
            ["realtimeInputConfig"] = new JsonObject
            {
                ["automaticActivityDetection"] = ActivityDetection(speech)
            },
            ["contextWindowCompression"] = new JsonObject { ["slidingWindow"] = new JsonObject() }
        };

        if (setup.Kind == LiveSessionKind.Interview)
        {
            session["tools"] = InterviewTools(speech);
        }

        return new JsonObject { ["setup"] = session };
    }

    private static string[] SessionInstructions(LiveSessionKind kind, SpeechOptions speech) =>
        kind == LiveSessionKind.Interview
            ? [speech.LiveSessionInstruction, speech.LiveDeliveryInstruction]
            : [speech.LiveDiscussionInstruction];

    private static JsonArray InterviewTools(SpeechOptions speech) =>
        new(new JsonObject
        {
            ["functionDeclarations"] = new JsonArray(
                ConclusionToolDeclaration(speech.LiveConclusionToolDescription),
                ConductToolDeclaration(speech.LiveConductToolDescription))
        });

    internal static JsonObject ConclusionDeclined(string callId) =>
        FunctionResponse(callId, ConclusionTool, new JsonObject
        {
            ["accepted"] = false,
            ["reason"] = ConclusionDeclinedReason
        });

    internal static JsonObject WarningAcknowledged(string callId, int warningsLeft, bool replyAlreadySpoken) =>
        FunctionResponse(callId, ConductTool, new JsonObject
        {
            ["interview_continues"] = true,
            ["warnings_left"] = Math.Max(warningsLeft, 0),
            ["reply_already_spoken"] = replyAlreadySpoken,
            ["next_step"] = replyAlreadySpoken ? WaitForApplicantStep : SpeakWarningStep
        });

    private static JsonObject FunctionResponse(string callId, string name, JsonObject response) =>
        new()
        {
            ["toolResponse"] = new JsonObject
            {
                ["functionResponses"] = new JsonArray(new JsonObject
                {
                    ["id"] = callId,
                    ["name"] = name,
                    ["response"] = response
                })
            }
        };

    private static JsonObject ConclusionToolDeclaration(string description) =>
        Described(new JsonObject { ["name"] = ConclusionTool }, description);

    private static JsonObject ConductToolDeclaration(string description) =>
        Described(
            new JsonObject
            {
                ["name"] = ConductTool,
                ["parameters"] = new JsonObject
                {
                    ["type"] = "OBJECT",
                    ["properties"] = new JsonObject
                    {
                        [ViolationArgument] = new JsonObject
                        {
                            ["type"] = "STRING",
                            ["enum"] = new JsonArray([.. Enum.GetValues<ConductViolation>().Select(violation => (JsonNode)ConsulMarkers.Name(violation))])
                        }
                    },
                    ["required"] = new JsonArray(ViolationArgument)
                }
            },
            description);

    private static JsonObject Described(JsonObject declaration, string description)
    {
        if (!string.IsNullOrWhiteSpace(description))
        {
            declaration["description"] = description;
        }

        return declaration;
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

    private static JsonArray SystemParts(string systemPrompt, params string[] instructions)
    {
        var parts = Text(systemPrompt);

        foreach (var instruction in instructions.Where(instruction => !string.IsNullOrWhiteSpace(instruction)))
        {
            parts.Add(new JsonObject { ["text"] = instruction });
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
