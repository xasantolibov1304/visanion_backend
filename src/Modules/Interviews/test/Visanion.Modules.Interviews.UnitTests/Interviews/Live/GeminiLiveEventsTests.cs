namespace Visanion.Modules.Interviews.UnitTests.Interviews.Live;

using System.Text.Json;
using Visanion.Common.Application.Ai;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Infrastructure.Speech;

public class GeminiLiveEventsTests
{
    [Fact]
    public void Read_TurnsServerContentIntoEventsInOrder()
    {
        using var message = JsonDocument.Parse(
            """
            {"serverContent":{
              "modelTurn":{"parts":[{"inlineData":{"mimeType":"audio/pcm;rate=24000","data":"AQI="}}]},
              "outputTranscription":{"text":"Why the US?"},
              "inputTranscription":{"text":"I want"},
              "turnComplete":true}}
            """);

        var events = GeminiLiveEvents.Read(message.RootElement, "gemini-live").ToList();

        Assert.Equal(
            [LiveConsulEventKind.ConsulAudio, LiveConsulEventKind.ConsulText, LiveConsulEventKind.ApplicantText, LiveConsulEventKind.ConsulTurnEnded],
            events.Select(liveEvent => liveEvent.Kind));
        Assert.Equal([1, 2], events[0].Audio);
        Assert.Equal("Why the US?", events[1].Text);
    }

    [Fact]
    public void Read_ReportsAnInterruption()
    {
        using var message = JsonDocument.Parse("""{"serverContent":{"interrupted":true}}""");

        Assert.Equal(LiveConsulEventKind.Interrupted, Assert.Single(GeminiLiveEvents.Read(message.RootElement, "m")).Kind);
    }

    [Fact]
    public void Read_CountsThoughtsAsOutputTokens()
    {
        using var message = JsonDocument.Parse(
            """{"usageMetadata":{"promptTokenCount":300,"responseTokenCount":40,"thoughtsTokenCount":10,"cachedContentTokenCount":100}}""");

        var usage = Assert.Single(GeminiLiveEvents.Read(message.RootElement, "gemini-live")).Usage;

        Assert.Equal(new ModelUsage("gemini-live", 300, 50, 100, 0), usage);
    }

    [Fact]
    public void Setup_AsksForAudioWithBothTranscriptsAndKeepsThePromptInTheSystemInstruction()
    {
        var setup = new LiveConsulSetup("You are a consul.", [new ModelMessage(ModelRole.User, "<interview_started />")], true);

        var json = GeminiLiveMessages.Setup(setup, Speech())["setup"]!;

        Assert.Equal("models/gemini-live", json["model"]!.GetValue<string>());
        Assert.Equal("AUDIO", json["generationConfig"]!["responseModalities"]![0]!.GetValue<string>());
        Assert.Equal("Charon", json["generationConfig"]!["speechConfig"]!["voiceConfig"]!["prebuiltVoiceConfig"]!["voiceName"]!.GetValue<string>());
        Assert.Equal("You are a consul.", json["systemInstruction"]!["parts"]![0]!["text"]!.GetValue<string>());
        Assert.NotNull(json["inputAudioTranscription"]);
        Assert.NotNull(json["outputAudioTranscription"]);
    }

    [Fact]
    public void Setup_AddsTheDeliveryInstructionAfterThePromptAndWaitsForThinkingPauses()
    {
        var setup = new LiveConsulSetup("You are a consul.", [], true);
        var speech = Speech(deliveryInstruction: "Speak naturally.", endOfSpeechSensitivity: "END_SENSITIVITY_LOW");

        var json = GeminiLiveMessages.Setup(setup, speech)["setup"]!;

        var parts = json["systemInstruction"]!["parts"]!.AsArray();
        Assert.Equal(["You are a consul.", "Speak naturally."], parts.Select(part => part!["text"]!.GetValue<string>()));
        var detection = json["realtimeInputConfig"]!["automaticActivityDetection"]!;
        Assert.Equal("END_SENSITIVITY_LOW", detection["endOfSpeechSensitivity"]!.GetValue<string>());
        Assert.Equal(800, detection["silenceDurationMs"]!.GetValue<int>());
    }

    [Fact]
    public void Setup_WithoutDeliverySettings_SendsOnlyThePrompt()
    {
        var json = GeminiLiveMessages.Setup(new LiveConsulSetup("p", [], true), Speech())["setup"]!;

        Assert.Single(json["systemInstruction"]!["parts"]!.AsArray());
        Assert.Null(json["realtimeInputConfig"]!["automaticActivityDetection"]!["endOfSpeechSensitivity"]);
    }

    [Fact]
    public void History_LetsTheConsulSpeakOnlyWhenItsTurnIsNext()
    {
        var waiting = new LiveConsulSetup("p", [new ModelMessage(ModelRole.User, "a"), new ModelMessage(ModelRole.Assistant, "q")], false);

        var json = GeminiLiveMessages.History(waiting)["clientContent"]!;

        Assert.False(json["turnComplete"]!.GetValue<bool>());
        Assert.Equal("model", json["turns"]![1]!["role"]!.GetValue<string>());
    }

    [Fact]
    public void Audio_SendsBase64PcmAt16Kilohertz()
    {
        var json = GeminiLiveMessages.Audio([1, 2, 3])["realtimeInput"]!["audio"]!;

        Assert.Equal("AQID", json["data"]!.GetValue<string>());
        Assert.Equal("audio/pcm;rate=16000", json["mimeType"]!.GetValue<string>());
    }

    private static SpeechOptions Speech(string deliveryInstruction = "", string endOfSpeechSensitivity = "") =>
        new()
        {
            LiveModel = "gemini-live",
            LiveVoice = "Charon",
            LiveSilenceMilliseconds = 800,
            LiveDeliveryInstruction = deliveryInstruction,
            LiveEndOfSpeechSensitivity = endOfSpeechSensitivity
        };
}
