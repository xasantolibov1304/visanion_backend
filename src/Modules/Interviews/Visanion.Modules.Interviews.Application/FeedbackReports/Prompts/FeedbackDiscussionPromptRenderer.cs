namespace Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;

using System.Globalization;
using System.Text;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.AnswerReviews;
using Visanion.Modules.Interviews.Domain.FeedbackCriteria;
using Visanion.Modules.Interviews.Domain.FeedbackReports;

internal static class FeedbackDiscussionPromptRenderer
{
    internal static string RenderReport(FeedbackReport report)
    {
        var text = new StringBuilder()
            .Append(CultureInfo.InvariantCulture, $"<feedback_report overall_score=\"{report.OverallScore}\" risk_level=\"{report.RiskLevel}\">\n")
            .Append(CultureInfo.InvariantCulture, $"<summary>{Escape(report.Summary)}</summary>\n");

        foreach (var criterion in report.Criteria.OrderBy(criterion => criterion.Criterion))
        {
            text.Append(RenderCriterion(criterion));
        }

        foreach (var review in report.AnswerReviews.OrderBy(review => review.TurnNumber))
        {
            text.Append(RenderAnswerReview(review));
        }

        return text.Append("</feedback_report>").ToString();
    }

    private static string RenderCriterion(FeedbackCriterion criterion) =>
        string.Create(
            CultureInfo.InvariantCulture,
            $"<criterion name=\"{criterion.Criterion}\" score=\"{criterion.Score}\">{Escape(criterion.Comment)}</criterion>\n");

    private static string RenderAnswerReview(AnswerReview review)
    {
        var text = new StringBuilder()
            .Append(CultureInfo.InvariantCulture, $"<answer_review turn=\"{review.TurnNumber}\" flagged=\"{Flag(review.IsFlagged)}\">\n")
            .Append(CultureInfo.InvariantCulture, $"<assessment>{Escape(review.Assessment)}</assessment>\n");

        if (review.BetterAnswer is { } betterAnswer)
        {
            text.Append(CultureInfo.InvariantCulture, $"<better_answer>{Escape(betterAnswer)}</better_answer>\n");
        }

        return text.Append("</answer_review>\n").ToString();
    }

    private static string Flag(bool isFlagged) => isFlagged ? "true" : "false";

    private static string Escape(string? text) => InterviewPromptRenderer.Escape(text ?? string.Empty);
}
