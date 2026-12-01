namespace Visanion.Modules.Documents.Application.Documents.Prompts;

using System.Text;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.ExtractedFields;

internal static class ExtractionPromptRenderer
{
    private static readonly string FieldNames = string.Join(", ", Enum.GetNames<DocumentField>());

    internal static string RenderSystemPrompt(string template, Document document, string kindName) =>
        new StringBuilder(template)
            .Replace("{{country}}", document.CountryCode)
            .Replace("{{visa_type}}", document.VisaTypeCode)
            .Replace("{{document_kind}}", kindName)
            .Replace("{{fields}}", FieldNames)
            .ToString();

    internal static string RenderUserMessage(Document document) => $"<document kind=\"{document.Kind}\" />";
}
