namespace Visanion.Modules.Interviews.UnitTests.Interviews.Live;

using System.Text.Json;
using Visanion.Common.Application.Ai;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Domain.Interviews;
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
    public void Read_TurnsTheEndInterviewCallIntoAConclusionRequestAndIgnoresOtherCalls()
    {
        using var message = JsonDocument.Parse(
            """{"toolCall":{"functionCalls":[{"id":"call-1","name":"end_interview","args":{}},{"id":"call-2","name":"other"}]}}""");

        var liveEvent = Assert.Single(GeminiLiveEvents.Read(message.RootElement, "m"));

        Assert.Equal(LiveConsulEventKind.ConclusionRequested, liveEvent.Kind);
        Assert.Equal("call-1", liveEvent.CallId);
    }

    [Fact]
    public void Setup_DeclaresTheEndInterviewTool()
    {
        var speech = new SpeechOptions { LiveModel = "gemini-live", LiveConclusionToolDescription = "End it." };

        var declaration = GeminiLiveMessages.Setup(new LiveConsulSetup("p", [], true), speech)["setup"]!["tools"]![0]!["functionDeclarations"]![0]!;

        Assert.Equal("end_interview", declaration["name"]!.GetValue<string>());
        Assert.Equal("End it.", declaration["description"]!.GetValue<string>());
    }

    [Fact]
    public void ConclusionDeclined_AnswersTheCallWithItsId()
    {
        var response = GeminiLiveMessages.ConclusionDeclined("call-1")["toolResponse"]!["functionResponses"]![0]!;

        Assert.Equal("call-1", response["id"]!.GetValue<string>());
        Assert.Equal("end_interview", response["name"]!.GetValue<string>());
        Assert.False(response["response"]!["accepted"]!.GetValue<bool>());
    }

    [Fact]
    public void Read_TurnsTheConductCallIntoAFlagWithItsViolation()
    {
        using var message = JsonDocument.Parse(
            """{"toolCall":{"functionCalls":[{"id":"call-1","name":"flag_conduct","args":{"violation":"wrong_language"}},{"id":"call-2","name":"flag_conduct","args":{"violation":"unknown"}}]}}""");

        var liveEvent = Assert.Single(GeminiLiveEvents.Read(message.RootElement, "m"));

        Assert.Equal(LiveConsulEventKind.ConductFlagged, liveEvent.Kind);
        Assert.Equal("call-1", liveEvent.CallId);
        Assert.Equal(ConductViolation.WrongLanguage, liveEvent.Violation);
    }

    [Fact]
    public void Setup_DeclaresTheConductToolWithItsViolations()
    {
        var speech = new SpeechOptions { LiveModel = "gemini-live", LiveConductToolDescription = "Flag it." };

        var declaration = GeminiLiveMessages.Setup(new LiveConsulSetup("p", [], true), speech)["setup"]!["tools"]![0]!["functionDeclarations"]![1]!;

        Assert.Equal("flag_conduct", declaration["name"]!.GetValue<string>());
        Assert.Equal("Flag it.", declaration["description"]!.GetValue<string>());
        Assert.Equal(
            ["misconduct", "off_topic", "wrong_language"],
            declaration["parameters"]!["properties"]!["violation"]!["enum"]!.AsArray().Select(value => value!.GetValue<string>()));
    }

    [Fact]
    public void Setup_AddsTheLiveSessionInstructionBeforeTheDeliveryInstruction()
    {
        var speech = new SpeechOptions { LiveModel = "m", LiveSessionInstruction = "No tags.", LiveDeliveryInstruction = "Speak." };

        var parts = GeminiLiveMessages.Setup(new LiveConsulSetup("p", [], true), speech)["setup"]!["systemInstruction"]!["parts"]!.AsArray();

        Assert.Equal(["p", "No tags.", "Speak."], parts.Select(part => part!["text"]!.GetValue<string>()));
    }

    [Fact]
    public void WarningAcknowledged_TellsTheConsulHowManyWarningsAreLeft()
    {
        var response = GeminiLiveMessages.WarningAcknowledged("call-1", 1, true)["toolResponse"]!["functionResponses"]![0]!;

        Assert.Equal("call-1", response["id"]!.GetValue<string>());
        Assert.Equal("flag_conduct", response["name"]!.GetValue<string>());
        Assert.Equal(1, response["response"]!["warnings_left"]!.GetValue<int>());
        Assert.True(response["response"]!["reply_already_spoken"]!.GetValue<bool>());
        Assert.Equal(GeminiLiveMessages.WaitForApplicantStep, response["response"]!["next_step"]!.GetValue<string>());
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
