namespace Visanion.Modules.Documents.Application.DocumentChecks.Prompts;

using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.DocumentFindings;

internal sealed record CheckDraft(RiskLevel RiskLevel, string Summary, IReadOnlyList<DocumentFinding> Findings);
