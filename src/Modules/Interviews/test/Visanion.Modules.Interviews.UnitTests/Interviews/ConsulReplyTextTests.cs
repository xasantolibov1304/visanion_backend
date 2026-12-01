namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.Interviews;

public class ConsulReplyTextTests
{
    [Fact]
    public void Append_ReleasesPlainTextAsItArrives()
    {
        var reply = new ConsulReplyText();

        Assert.Equal("Who pays ", reply.Append("Who pays "));
        Assert.Equal("for it?", reply.Append("for it?"));
        Assert.Equal(string.Empty, reply.Flush());
        Assert.False(reply.IsClosing);
        Assert.Equal("Who pays for it?", reply.Text);
    }

    [Fact]
    public void Append_HoldsBackAMarkerSplitAcrossChunksAndNeverReleasesIt()
    {
        var reply = new ConsulReplyText();

        var released = reply.Append("That is all. <interview_")
                       + reply.Append("complete />")
                       + reply.Flush();

        Assert.Equal("That is all. ", released);
        Assert.True(reply.IsClosing);
        Assert.Equal("That is all.", reply.Text);
    }

    [Fact]
    public void Flush_ReleasesHeldTextThatTurnedOutNotToBeTheMarker()
    {
        var reply = new ConsulReplyText();

        var released = reply.Append("Is 3 <") + reply.Append(" 5?") + reply.Flush();

        Assert.Equal("Is 3 < 5?", released);
        Assert.False(reply.IsClosing);
    }

    [Fact]
    public void Text_WhenOnlyTheMarkerArrives_IsEmpty()
    {
        var reply = new ConsulReplyText();

        reply.Append(ConsulMarkers.Closing);

        Assert.True(reply.IsClosing);
        Assert.Equal(string.Empty, reply.Text);
        Assert.Equal(string.Empty, reply.Flush());
    }

    [Fact]
    public void Append_HoldsBackAWarningMarkerSplitAcrossChunksAndReportsItsViolation()
    {
        var reply = new ConsulReplyText();

        var released = reply.Append("<warning rea")
                       + reply.Append("son=\"wrong_language\" />English, ")
                       + reply.Append("please.")
                       + reply.Flush();

        Assert.Equal("English, please.", released);
        Assert.Equal(ConductViolation.WrongLanguage, reply.Violation);
        Assert.False(reply.IsClosing);
    }

    [Fact]
    public void Violation_ReadsTheTerminationReason()
    {
        var reply = new ConsulReplyText();

        reply.Append("<interview_terminated reason=\"misconduct\" />This interview is over.");

        Assert.Equal(ConductViolation.Misconduct, reply.Violation);
        Assert.Equal("This interview is over.", reply.Text);
    }

    [Fact]
    public void Violation_IgnoresAnUnknownReason()
    {
        var reply = new ConsulReplyText();

        reply.Append("<warning reason=\"rude\" />Why this university?");

        Assert.Null(reply.Violation);
        Assert.Equal("Why this university?", reply.Text);
    }
}
