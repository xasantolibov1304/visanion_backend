namespace Visanion.Modules.Interviews.Application.Interviews.Prompts;

using System.Globalization;
using System.Text;
using Visanion.Common.Application.Ai;
using Visanion.Modules.Interviews.Application.Abstractions.Documents;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.InterviewTurns;

internal static class InterviewPromptRenderer
{
    internal const string StartMarker = "<interview_started />";
    internal const string NotProvided = "not provided";

    private const string DateFormat = "yyyy-MM-dd";
    private const string ListSeparator = ", ";

    internal static string RenderSystemPrompt(
        string template,
        Interview interview,
        ApplicantProfile profile,
        IReadOnlyList<string> questions,
        InterviewOptions options) =>
        new StringBuilder(template)
            .Replace("{{country}}", interview.CountryCode)
            .Replace("{{visa_type}}", interview.VisaTypeCode)
            .Replace("{{language}}", interview.Language)
            .Replace("{{difficulty}}", interview.Difficulty.ToString())
            .Replace("{{min_turns}}", Number(interview.MinTurns))
            .Replace("{{max_turns}}", Number(interview.MaxTurns))
            .Replace("{{off_topic_warning_limit}}", Number(options.OffTopicWarningLimit))
            .Replace("{{wrong_language_warning_limit}}", Number(options.WrongLanguageWarningLimit))
            .Replace("{{questions}}", RenderQuestions(questions))
            .Replace("{{profile}}", RenderProfile(profile))
            .ToString();

    internal static IReadOnlyList<ModelMessage> RenderMessages(
        IReadOnlyList<InterviewTurn> previousTurns,
        IReadOnlyList<ApplicantDocument> documents)
    {
        List<ModelMessage> messages = [new(ModelRole.User, WithDocuments(documents, StartMarker))];

        foreach (var turn in previousTurns.Where(turn => turn is { IsAsked: true, IsAnswered: true }))
        {
            messages.Add(new ModelMessage(ModelRole.Assistant, ConsulMarkers.WithWarning(turn.Warning, turn.Question!)));
            messages.Add(new ModelMessage(ModelRole.User, WrapAnswer(turn.Answer!)));
        }

        return messages;
    }

    internal static string WithDocuments(IReadOnlyList<ApplicantDocument> documents, string text) =>
        documents.Count == 0 ? text : $"{RenderDocuments(documents)}\n{text}";

    internal static string RenderDocuments(IReadOnlyList<ApplicantDocument> documents)
    {
        var text = new StringBuilder("<applicant_documents>\n");

        foreach (var document in documents)
        {
            text.Append(CultureInfo.InvariantCulture, $"<document kind=\"{Escape(document.Kind)}\">\n");

            foreach (var fact in document.Facts)
            {
                text.Append(CultureInfo.InvariantCulture, $"<fact name=\"{Escape(fact.Name)}\">{Escape(fact.Value)}</fact>\n");
            }

            text.Append("</document>\n");
        }

        return text.Append("</applicant_documents>").ToString();
    }

    internal static string WrapAnswer(string answer) => $"<answer>{Escape(answer)}</answer>";

    internal static string Escape(string text) =>
        text.Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal);

    private static string RenderQuestions(IReadOnlyList<string> questions) =>
        string.Join('\n', questions.Select((question, index) => $"{index + 1}. {question}"));

    internal static string RenderProfile(ApplicantProfile profile)
    {
        var lines = new List<string> { $"Citizenship: {profile.CountryCode}" };

        if (profile.Onboarding is { } onboarding)
        {
            lines.AddRange(
            [
                $"DS-160: {onboarding.Ds160Status}",
                $"Interview booking: {onboarding.InterviewBooking ?? NotProvided}",
                $"Interview date: {Format(onboarding.InterviewDate)}",
                $"Ready documents: {List(onboarding.ReadyDocuments)}",
                $"Previous visa outcome: {onboarding.PreviousVisaOutcome}",
                $"Refusal count: {onboarding.RefusalCount?.ToString(CultureInfo.InvariantCulture) ?? NotProvided}",
                $"Last refusal: {Format(onboarding.LastRefusedOn)}",
                $"English level: {onboarding.EnglishLevel}",
                $"Concerns: {List(onboarding.Concerns)}"
            ]);
        }

        return string.Join('\n', lines);
    }

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Format(DateOnly? date) =>
        date?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? NotProvided;

    private static string List(IReadOnlyList<string> values) =>
        values.Count == 0 ? NotProvided : string.Join(ListSeparator, values);
}
