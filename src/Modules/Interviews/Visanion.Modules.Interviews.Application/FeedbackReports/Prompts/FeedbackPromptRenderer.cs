namespace Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;

using System.Globalization;
using System.Text;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.InterviewTurns;

internal static class FeedbackPromptRenderer
{
    internal const string NotTerminated = "none";

    internal static string RenderSystemPrompt(string template, Interview interview, ApplicantProfile profile) =>
        new StringBuilder(template)
            .Replace("{{country}}", interview.CountryCode)
            .Replace("{{visa_type}}", interview.VisaTypeCode)
            .Replace("{{language}}", interview.Language)
            .Replace("{{feedback_language}}", interview.FeedbackLanguage)
            .Replace("{{difficulty}}", interview.Difficulty.ToString())
            .Replace("{{terminated_for}}", TerminatedFor(interview))
            .Replace("{{profile}}", InterviewPromptRenderer.RenderProfile(profile))
            .ToString();

    internal static string RenderTranscript(IReadOnlyList<InterviewTurn> answeredTurns)
    {
        var transcript = new StringBuilder("<transcript>\n");

        foreach (var turn in answeredTurns)
        {
            transcript
                .Append(CultureInfo.InvariantCulture, $"<turn number=\"{turn.Number}\"{WarningAttribute(turn)}>\n")
                .Append(CultureInfo.InvariantCulture, $"<question>{InterviewPromptRenderer.Escape(turn.Question!)}</question>\n")
                .Append(CultureInfo.InvariantCulture, $"<answer>{InterviewPromptRenderer.Escape(turn.Answer!)}</answer>\n")
                .Append("</turn>\n");
        }

        return transcript.Append("</transcript>").ToString();
    }

    private static string WarningAttribute(InterviewTurn turn) =>
        turn.Warning is { } warning ? $" consul_warning=\"{ConsulMarkers.Name(warning)}\"" : string.Empty;

    private static string TerminatedFor(Interview interview) =>
        interview.TerminatedFor is { } violation ? ConsulMarkers.Name(violation) : NotTerminated;
}
