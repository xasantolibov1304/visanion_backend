namespace Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentCheck;

using Visanion.Modules.Documents.Application.DocumentChecks.GetMyDocumentChecks;

public sealed record DocumentCheckResponse(
    DocumentCheckSummaryResponse Check,
    string? Summary,
    IReadOnlyList<Guid> DocumentIds,
    IReadOnlyList<DocumentFindingResponse> Findings);
