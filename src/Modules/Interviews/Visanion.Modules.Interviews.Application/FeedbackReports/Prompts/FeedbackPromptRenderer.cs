namespace Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;

using System.Globalization;
using System.Text;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.InterviewTurns;

internal static class FeedbackPromptRenderer
{
    internal static string RenderSystemPrompt(string template, Interview interview, ApplicantProfile profile) =>
        new StringBuilder(template)
            .Replace("{{country}}", interview.CountryCode)
            .Replace("{{visa_type}}", interview.VisaTypeCode)
            .Replace("{{language}}", interview.Language)
            .Replace("{{feedback_language}}", interview.FeedbackLanguage)
            .Replace("{{difficulty}}", interview.Difficulty.ToString())
            .Replace("{{profile}}", InterviewPromptRenderer.RenderProfile(profile))
            .ToString();

    internal static string RenderTranscript(IReadOnlyList<InterviewTurn> answeredTurns)
    {
        var transcript = new StringBuilder("<transcript>\n");

        foreach (var turn in answeredTurns)
        {
            transcript
                .Append(CultureInfo.InvariantCulture, $"<turn number=\"{turn.Number}\">\n")
                .Append(CultureInfo.InvariantCulture, $"<question>{InterviewPromptRenderer.Escape(turn.Question!)}</question>\n")
                .Append(CultureInfo.InvariantCulture, $"<answer>{InterviewPromptRenderer.Escape(turn.Answer!)}</answer>\n")
                .Append("</turn>\n");
        }

        return transcript.Append("</transcript>").ToString();
    }
}
