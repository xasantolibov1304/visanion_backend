namespace Visanion.Modules.Interviews.Infrastructure.Speech;

using System.Text.Json;
using Visanion.Common.Application.Ai;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.Interviews;

internal static class GeminiLiveEvents
{
    internal static bool IsSetupComplete(JsonElement message) => message.TryGetProperty("setupComplete", out _);

    internal static bool IsGoAway(JsonElement message) => message.TryGetProperty("goAway", out _);

    internal static IEnumerable<LiveConsulEvent> Read(JsonElement message, string model)
    {
        if (message.TryGetProperty("serverContent", out var content))
        {
            foreach (var liveEvent in ReadContent(content))
            {
                yield return liveEvent;
            }
        }

        foreach (var liveEvent in FunctionCalls(message))
        {
            yield return liveEvent;
        }

        if (message.TryGetProperty("usageMetadata", out var usage))
        {
            yield return LiveConsulEvent.UsageReported(new ModelUsage(
                model,
                Count(usage, "promptTokenCount"),
                Count(usage, "responseTokenCount") + Count(usage, "thoughtsTokenCount"),
                Count(usage, "cachedContentTokenCount"),
                0));
        }
    }

    private static IEnumerable<LiveConsulEvent> ReadContent(JsonElement content)
    {
        foreach (var audio in Audio(content))
        {
            yield return LiveConsulEvent.ConsulAudio(audio);
        }

        if (Transcript(content, "outputTranscription") is { } consulText)
        {
            yield return LiveConsulEvent.ConsulText(consulText);
        }

        if (Transcript(content, "inputTranscription") is { } applicantText)
        {
            yield return LiveConsulEvent.ApplicantText(applicantText);
        }

        if (IsTrue(content, "interrupted"))
        {
            yield return LiveConsulEvent.Interrupted();
        }

        if (IsTrue(content, "turnComplete"))
        {
            yield return LiveConsulEvent.ConsulTurnEnded();
        }
    }

    private static IEnumerable<LiveConsulEvent> FunctionCalls(JsonElement message)
    {
        if (!message.TryGetProperty("toolCall", out var toolCall)
            || !toolCall.TryGetProperty("functionCalls", out var calls)
            || calls.ValueKind != JsonValueKind.Array)
        {
            yield break;
        }

        foreach (var call in calls.EnumerateArray())
        {
            if (FunctionCall(call) is { } liveEvent)
            {
                yield return liveEvent;
            }
        }
    }

    private static LiveConsulEvent? FunctionCall(JsonElement call)
    {
        if (Text(call, "id") is not { } id)
        {
            return null;
        }

        return Text(call, "name") switch
        {
            GeminiLiveMessages.ConclusionTool => LiveConsulEvent.ConclusionRequested(id),
            GeminiLiveMessages.ConductTool when Violation(call) is { } violation => LiveConsulEvent.ConductFlagged(id, violation),
            _ => null
        };
    }

    private static ConductViolation? Violation(JsonElement call) =>
        call.TryGetProperty("args", out var args)
            ? ConsulMarkers.Parse(Text(args, GeminiLiveMessages.ViolationArgument))
            : null;

    private static string? Text(JsonElement element, string name) =>
        element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static IEnumerable<byte[]> Audio(JsonElement content)
    {
        if (!content.TryGetProperty("modelTurn", out var turn) || !turn.TryGetProperty("parts", out var parts))
        {
            yield break;
        }

        foreach (var part in parts.EnumerateArray())
        {
            if (part.TryGetProperty("inlineData", out var inline)
                && inline.TryGetProperty("data", out var data)
                && data.GetString() is { Length: > 0 } base64)
            {
                yield return Convert.FromBase64String(base64);
            }
        }
    }

    private static string? Transcript(JsonElement content, string name) =>
        content.TryGetProperty(name, out var transcription)
        && transcription.TryGetProperty("text", out var text)
        && text.GetString() is { Length: > 0 } value
            ? value
            : null;

    private static bool IsTrue(JsonElement content, string name) =>
        content.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;

    private static int Count(JsonElement usage, string name) =>
        usage.TryGetProperty(name, out var value) && value.TryGetInt32(out var count) ? count : 0;
}
