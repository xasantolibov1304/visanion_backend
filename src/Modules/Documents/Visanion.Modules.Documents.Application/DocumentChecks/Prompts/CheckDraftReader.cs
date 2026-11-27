namespace Visanion.Modules.Documents.Application.DocumentChecks.Prompts;

using System.Text.Json;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.DocumentFindings;

internal static class CheckDraftReader
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    internal static Result<CheckDraft> Read(string json)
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

        if (raw?.Findings is null
            || raw.Findings.Count > DocumentLimits.MaxFindings
            || !Enum.TryParse<RiskLevel>(raw.RiskLevel, out var riskLevel)
            || !Enum.IsDefined(riskLevel)
            || !IsText(raw.Summary, DocumentLimits.SummaryMaxLength))
        {
            return Invalid();
        }

        var findings = ReadFindings(raw.Findings);

        return findings is null ? Invalid() : new CheckDraft(riskLevel, raw.Summary!.Trim(), findings);
    }

    private static List<DocumentFinding>? ReadFindings(IReadOnlyList<RawFinding> rawFindings)
    {
        List<DocumentFinding> findings = [];

        foreach (var raw in rawFindings)
        {
            if (!Enum.TryParse<FindingSeverity>(raw.Severity, out var severity)
                || !Enum.IsDefined(severity)
                || !IsText(raw.Title, DocumentLimits.FindingTitleMaxLength)
                || !IsText(raw.Detail, DocumentLimits.FindingDetailMaxLength))
            {
                return null;
            }

            findings.Add(DocumentFinding.Create(findings.Count + 1, severity, raw.Title!.Trim(), raw.Detail!.Trim()));
        }

        return findings;
    }

    private static bool IsText(string? text, int maxLength) =>
        !string.IsNullOrWhiteSpace(text) && text.Trim().Length <= maxLength;

    private static Result<CheckDraft> Invalid() => Result.Failure<CheckDraft>(DocumentCheckErrors.ModelOutputInvalid);

    private sealed record RawDraft(string? RiskLevel, string? Summary, IReadOnlyList<RawFinding>? Findings);

    private sealed record RawFinding(string? Severity, string? Title, string? Detail);
}
