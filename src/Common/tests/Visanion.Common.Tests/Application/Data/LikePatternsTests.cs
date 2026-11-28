namespace Visanion.Common.Tests.Application.Data;

using Visanion.Common.Application.Data;

public class LikePatternsTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Contains_WhenTextIsBlank_ReturnsNull(string? text)
    {
        Assert.Null(LikePatterns.Contains(text));
    }

    [Fact]
    public void Contains_TrimsAndWrapsTheText()
    {
        Assert.Equal("%ali%", LikePatterns.Contains("  ali "));
    }

    [Fact]
    public void Contains_EscapesWildcardsAndTheEscapeCharacter()
    {
        Assert.Equal(@"%50\%\_off\\%", LikePatterns.Contains(@"50%_off\"));
    }
}
