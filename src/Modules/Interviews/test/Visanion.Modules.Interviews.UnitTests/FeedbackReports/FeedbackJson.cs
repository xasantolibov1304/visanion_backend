namespace Visanion.Modules.Interviews.UnitTests.FeedbackReports;

internal static class FeedbackJson
{
    public const string Valid =
        """
        {
          "overallScore": 72,
          "riskLevel": "Medium",
          "summary": "  Clear purpose, but the funding answer was vague.  ",
          "criteria": [
            { "criterion": "Clarity", "score": 80, "comment": "Short, direct answers." },
            { "criterion": "Consistency", "score": 65, "comment": "Funding details changed." }
          ],
          "answers": [
            { "turnNumber": 1, "assessment": "Good.", "betterAnswer": "", "flagged": false }
          ]
        }
        """;

    public static string With(string from, string to) => Valid.Replace(from, to, StringComparison.Ordinal);
}
