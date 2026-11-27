namespace Visanion.Modules.Interviews.UnitTests.FeedbackReports;

using Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;
using Visanion.Modules.Interviews.Domain.FeedbackCriteria;
using Visanion.Modules.Interviews.Domain.FeedbackReports;

public class FeedbackDraftReaderTests
{
    private static readonly int[] AnsweredTurns = [1, 2];

    [Fact]
    public void Read_ParsesAValidDraft()
    {
        var draft = FeedbackDraftReader.Read(FeedbackJson.Valid, AnsweredTurns);

        Assert.True(draft.IsSuccess);
        Assert.Equal(72, draft.Data.OverallScore);
        Assert.Equal(RiskLevel.Medium, draft.Data.RiskLevel);
        Assert.Equal("Clear purpose, but the funding answer was vague.", draft.Data.Summary);
        Assert.Equal([FeedbackCriterionKind.Clarity, FeedbackCriterionKind.Consistency], draft.Data.Criteria.Select(c => c.Criterion));
        Assert.Null(Assert.Single(draft.Data.AnswerReviews).BetterAnswer);
    }

    [Theory]
    [InlineData("\"overallScore\": 72", "\"overallScore\": 140")]
    [InlineData("\"score\": 80", "\"score\": -5")]
    [InlineData("\"Clarity\"", "\"Honesty\"")]
    [InlineData("\"Consistency\"", "\"Clarity\"")]
    [InlineData("\"Medium\"", "\"Approved\"")]
    [InlineData("\"turnNumber\": 1", "\"turnNumber\": 9")]
    [InlineData("\"overallScore\": 72,", "\"overallScore\": 72")]
    public void Read_RejectsADraftThatBreaksARule(string from, string to)
    {
        var draft = FeedbackDraftReader.Read(FeedbackJson.With(from, to), AnsweredTurns);

        Assert.Equal(FeedbackReportErrors.ModelOutputInvalid, draft.Error);
    }

    [Fact]
    public void Schema_HasNoFieldForAVisaDecision()
    {
        Assert.DoesNotContain("approved", FeedbackDraftSchema.Json, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("refused", FeedbackDraftSchema.Json, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"additionalProperties\":false", FeedbackDraftSchema.Json);
    }
}
