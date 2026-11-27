namespace Visanion.Modules.Documents.Application.Documents.Prompts;

using System.Text.Json;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.ExtractedFields;

internal static class ExtractionDraftReader
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    internal static Result<ExtractionDraft> Read(string json)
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

        if (raw?.KindMatches is not { } kindMatches || raw.Fields is null)
        {
            return Invalid();
        }

        var fields = ReadFields(raw.Fields);

        return fields is null ? Invalid() : new ExtractionDraft(kindMatches, fields);
    }

    private static List<ExtractedField>? ReadFields(IReadOnlyList<RawField> rawFields)
    {
        List<ExtractedField> fields = [];

        foreach (var raw in rawFields)
        {
            if (!Enum.TryParse<DocumentField>(raw.Field, out var field)
                || !Enum.IsDefined(field)
                || fields.Exists(existing => existing.Field == field))
            {
                return null;
            }

            var value = raw.Value?.Trim();
            if (string.IsNullOrEmpty(value))
            {
                continue;
            }

            if (value.Length > DocumentLimits.FieldValueMaxLength)
            {
                return null;
            }

            fields.Add(ExtractedField.Create(field, value));
        }

        return fields;
    }

    private static Result<ExtractionDraft> Invalid() => Result.Failure<ExtractionDraft>(DocumentErrors.ModelOutputInvalid);

    private sealed record RawDraft(bool? KindMatches, IReadOnlyList<RawField>? Fields);

    private sealed record RawField(string? Field, string? Value);
}
