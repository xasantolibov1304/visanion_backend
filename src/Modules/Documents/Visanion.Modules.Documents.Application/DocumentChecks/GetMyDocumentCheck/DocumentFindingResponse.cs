namespace Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentCheck;

using Visanion.Modules.Documents.Domain.DocumentFindings;

public sealed record DocumentFindingResponse(int Number, FindingSeverity Severity, string Title, string Detail);
