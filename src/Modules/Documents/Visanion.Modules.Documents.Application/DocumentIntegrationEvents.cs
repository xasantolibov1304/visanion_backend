namespace Visanion.Modules.Documents.Application;

using Visanion.Common.Application.Ai;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.IntegrationEvents;

internal static class DocumentIntegrationEvents
{
    internal const string ExtractionPurpose = "DocumentExtraction";
    internal const string CheckPurpose = "DocumentCheck";

    internal static DocumentUploadedIntegrationEvent Uploaded(Document document, DateTime utcNow) =>
        new(
            Guid.NewGuid(),
            utcNow,
            document.Id,
            document.UserId,
            document.CountryCode,
            document.VisaTypeCode,
            document.Kind.ToString());

    internal static DocumentCheckRequestedIntegrationEvent CheckRequested(DocumentCheck check, DateTime utcNow) =>
        new(Guid.NewGuid(), utcNow, check.Id, check.UserId);

    internal static AiUsageRecordedIntegrationEvent AiUsage(
        Guid userId,
        Guid sourceId,
        string purpose,
        ModelUsage usage,
        DateTime utcNow) =>
        new(
            Guid.NewGuid(),
            utcNow,
            userId,
            sourceId,
            purpose,
            usage.ModelId,
            usage.InputTokens,
            usage.OutputTokens,
            usage.CacheReadTokens,
            usage.CacheWriteTokens);
}
