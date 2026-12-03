namespace Visanion.Modules.Interviews.UnitTests.Interviews.Live;

using Visanion.Common.Application.Ai;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Infrastructure.Speech;

public class GeminiLiveMessagesTests
{
    private static readonly SpeechOptions Speech = new()
    {
        LiveModel = "live-model",
        LiveSessionInstruction = "interview session rules",
        LiveDeliveryInstruction = "consulate window delivery",
        LiveDiscussionInstruction = "coach delivery"
    };

    [Fact]
    public void Setup_ForAnInterview_DeclaresTheInterviewTools()
    {
        var message = GeminiLiveMessages.Setup(Setup(LiveSessionKind.Interview), Speech);

        var session = message["setup"]!;
        Assert.NotNull(session["tools"]);
        Assert.Contains("consulate window delivery", session["systemInstruction"]!.ToJsonString());
    }

    [Fact]
    public void Setup_ForAFeedbackDiscussion_LeavesOutTheInterviewToolsAndRules()
    {
        var message = GeminiLiveMessages.Setup(Setup(LiveSessionKind.FeedbackDiscussion), Speech);

        var session = message["setup"]!;
        var instruction = session["systemInstruction"]!.ToJsonString();
        Assert.Null(session["tools"]);
        Assert.Contains("coach delivery", instruction);
        Assert.DoesNotContain("interview session rules", instruction);
        Assert.DoesNotContain("consulate window delivery", instruction);
    }

    private static LiveConsulSetup Setup(LiveSessionKind kind) =>
        new("system prompt", [new ModelMessage(ModelRole.User, "context")], ConsulSpeaksFirst: true, kind);
}
