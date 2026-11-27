namespace Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;

using System.Text.Json;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Domain.AnswerReviews;
using Visanion.Modules.Interviews.Domain.FeedbackCriteria;
using Visanion.Modules.Interviews.Domain.FeedbackReports;

internal static class FeedbackDraftReader
{
    private const int MinScore = 0;
    private const int MaxScore = 100;

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    internal static Result<FeedbackDraft> Read(string json, IReadOnlyCollection<int> answeredTurnNumbers)
    {
        RawDraft? raw;
        try
        {
            raw = JsonSerializer.Deserialize<RawDraft>(json, SerializerOptions);
        }
        catch (JsonException)
        {
            return Invalid();
        }

        if (raw?.Criteria is null || raw.Answers is null
            || !IsScore(raw.OverallScore)
            || !Enum.TryParse<RiskLevel>(raw.RiskLevel, out var riskLevel)
            || string.IsNullOrWhiteSpace(raw.Summary))
        {
            return Invalid();
        }

        var criteria = ReadCriteria(raw.Criteria);
        var reviews = ReadReviews(raw.Answers, answeredTurnNumbers);

        return criteria is null || reviews is null
            ? Invalid()
            : new FeedbackDraft(raw.OverallScore, riskLevel, raw.Summary.Trim(), criteria, reviews);
    }

    private static List<FeedbackCriterion>? ReadCriteria(IReadOnlyList<RawCriterion> rawCriteria)
    {
        List<FeedbackCriterion> criteria = [];

        foreach (var raw in rawCriteria)
        {
            if (!Enum.TryParse<FeedbackCriterionKind>(raw.Criterion, out var kind)
                || !Enum.IsDefined(kind)
                || criteria.Exists(existing => existing.Criterion == kind)
                || !IsScore(raw.Score)
                || string.IsNullOrWhiteSpace(raw.Comment))
            {
                return null;
            }

            criteria.Add(FeedbackCriterion.Create(kind, raw.Score, raw.Comment.Trim()));
        }

        return criteria.Count == 0 ? null : criteria;
    }

    private static List<AnswerReview>? ReadReviews(
        IReadOnlyList<RawAnswer> rawAnswers,
        IReadOnlyCollection<int> answeredTurnNumbers)
    {
        List<AnswerReview> reviews = [];

        foreach (var raw in rawAnswers)
        {
            if (!answeredTurnNumbers.Contains(raw.TurnNumber)
                || reviews.Exists(existing => existing.TurnNumber == raw.TurnNumber)
                || string.IsNullOrWhiteSpace(raw.Assessment))
            {
                return null;
            }

            var betterAnswer = string.IsNullOrWhiteSpace(raw.BetterAnswer) ? null : raw.BetterAnswer.Trim();

            reviews.Add(AnswerReview.Create(raw.TurnNumber, raw.Assessment.Trim(), betterAnswer, raw.Flagged));
        }

        return reviews;
    }

    private static bool IsScore(int score) => score is >= MinScore and <= MaxScore;

    private static Result<FeedbackDraft> Invalid() => Result.Failure<FeedbackDraft>(FeedbackReportErrors.ModelOutputInvalid);

    private sealed record RawDraft(
        int OverallScore,
        string? RiskLevel,
        string? Summary,
        IReadOnlyList<RawCriterion>? Criteria,
        IReadOnlyList<RawAnswer>? Answers);

    private sealed record RawCriterion(string? Criterion, int Score, string? Comment);

    private sealed record RawAnswer(int TurnNumber, string? Assessment, string? BetterAnswer, bool Flagged);
}
