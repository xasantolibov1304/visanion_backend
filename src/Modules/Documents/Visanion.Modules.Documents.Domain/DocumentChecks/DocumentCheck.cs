namespace Visanion.Modules.Documents.Domain.DocumentChecks;

using Visanion.Common.Domain;
using Visanion.Modules.Documents.Domain.DocumentFindings;

public sealed class DocumentCheck
{
    private readonly List<DocumentFinding> _findings = [];

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string CountryCode { get; set; } = string.Empty;
    public string VisaTypeCode { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public Guid[] DocumentIds { get; set; } = [];
    public DocumentCheckStatus Status { get; set; }
    public Guid? PromptVersionId { get; set; }
    public RiskLevel? RiskLevel { get; set; }
    public string? Summary { get; set; }
    public string? FailureCode { get; set; }
    public int AttemptCount { get; set; }
    public IReadOnlyCollection<DocumentFinding> Findings => _findings;
    public DateTime RequestedOnUtc { get; set; }
    public DateTime? CompletedOnUtc { get; set; }

    public bool IsPending => Status == DocumentCheckStatus.Pending;

    public static DocumentCheck Request(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        string language,
        IEnumerable<Guid> documentIds,
        DateTime utcNow) =>
        new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CountryCode = countryCode,
            VisaTypeCode = visaTypeCode,
            Language = language,
            DocumentIds = [.. documentIds],
            Status = DocumentCheckStatus.Pending,
            RequestedOnUtc = utcNow
        };

    public bool IsOwnedBy(Guid userId) => UserId == userId;

    public Result Complete(
        Guid promptVersionId,
        RiskLevel riskLevel,
        string summary,
        IEnumerable<DocumentFinding> findings,
        DateTime utcNow)
    {
        if (!IsPending)
        {
            return Result.Failure(DocumentCheckErrors.NotPending);
        }

        PromptVersionId = promptVersionId;
        RiskLevel = riskLevel;
        Summary = summary;
        _findings.AddRange(findings.Select(Attach));
        Status = DocumentCheckStatus.Ready;
        FailureCode = null;
        AttemptCount++;
        CompletedOnUtc = utcNow;

        return Result.Success();
    }

    public void RecordFailedAttempt(string failureCode, int maxAttempts, DateTime utcNow)
    {
        AttemptCount++;
        FailureCode = failureCode;

        if (AttemptCount >= maxAttempts)
        {
            Fail(failureCode, utcNow);
        }
    }

    public void Fail(string failureCode, DateTime utcNow)
    {
        if (!IsPending)
        {
            return;
        }

        Status = DocumentCheckStatus.Failed;
        FailureCode = failureCode;
        CompletedOnUtc = utcNow;
    }

    private DocumentFinding Attach(DocumentFinding finding)
    {
        finding.DocumentCheckId = Id;
        return finding;
    }
}
