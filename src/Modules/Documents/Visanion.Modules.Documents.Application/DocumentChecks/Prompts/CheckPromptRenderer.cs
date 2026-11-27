namespace Visanion.Modules.Documents.Application.DocumentChecks.Prompts;

using System.Globalization;
using System.Text;
using Visanion.Modules.Documents.Application.Prompts;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.Documents;

internal static class CheckPromptRenderer
{
    internal static string RenderSystemPrompt(string template, DocumentCheck check) =>
        new StringBuilder(template)
            .Replace("{{country}}", check.CountryCode)
            .Replace("{{visa_type}}", check.VisaTypeCode)
            .Replace("{{language}}", check.Language)
            .ToString();

    internal static string RenderDocuments(IReadOnlyList<Document> documents)
    {
        var text = new StringBuilder("<documents>\n");

        for (var index = 0; index < documents.Count; index++)
        {
            var document = documents[index];
            var kindMatches = document.KindMatches == true ? "true" : "false";

            text.Append(CultureInfo.InvariantCulture, $"<document number=\"{index + 1}\" kind=\"{document.Kind}\" kind_matches=\"{kindMatches}\">\n");

            foreach (var field in document.Fields.OrderBy(field => field.Field))
            {
                text.Append(CultureInfo.InvariantCulture, $"<field name=\"{field.Field}\">{PromptText.Escape(field.Value)}</field>\n");
            }

            text.Append("</document>\n");
        }

        return text.Append("</documents>").ToString();
    }
}
