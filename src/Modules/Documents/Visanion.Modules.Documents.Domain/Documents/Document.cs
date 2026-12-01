namespace Visanion.Modules.Documents.Domain.Documents;

using Visanion.Common.Domain;
using Visanion.Modules.Documents.Domain.ExtractedFields;

public sealed class Document
{
    private readonly List<ExtractedField> _fields = [];

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string CountryCode { get; set; } = string.Empty;
    public string VisaTypeCode { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string StorageKey { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; }
    public Guid? PromptVersionId { get; set; }
    public bool? KindMatches { get; set; }
    public string? FailureCode { get; set; }
    public int AttemptCount { get; set; }
    public IReadOnlyCollection<ExtractedField> Fields => _fields;
    public DateTime UploadedOnUtc { get; set; }
    public DateTime? AnalyzedOnUtc { get; set; }
    public DateTime FileExpiresOnUtc { get; set; }
    public DateTime? FileDeletedOnUtc { get; set; }

    public bool IsPending => Status == DocumentStatus.Pending;

    public bool HasFile => FileDeletedOnUtc is null;

    public static Document Upload(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        string kind,
        string fileName,
        string contentType,
        long sizeBytes,
        DateTime fileExpiresOnUtc,
        DateTime utcNow)
    {
        var id = Guid.NewGuid();

        return new Document
        {
            Id = id,
            UserId = userId,
            CountryCode = countryCode,
            VisaTypeCode = visaTypeCode,
            Kind = kind,
            FileName = fileName,
            ContentType = contentType,
            SizeBytes = sizeBytes,
            StorageKey = $"documents/{userId:N}/{id:N}",
            Status = DocumentStatus.Pending,
            UploadedOnUtc = utcNow,
            FileExpiresOnUtc = fileExpiresOnUtc
        };
    }

    public bool IsOwnedBy(Guid userId) => UserId == userId;

    public Result CompleteAnalysis(
        Guid promptVersionId,
        bool kindMatches,
        IEnumerable<ExtractedField> fields,
        DateTime utcNow)
    {
        if (!IsPending)
        {
            return Result.Failure(DocumentErrors.NotPending);
        }

        PromptVersionId = promptVersionId;
        KindMatches = kindMatches;
        _fields.AddRange(fields.Select(Attach));
        Status = DocumentStatus.Ready;
        FailureCode = null;
        AttemptCount++;
        AnalyzedOnUtc = utcNow;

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

        Status = DocumentStatus.Failed;
        FailureCode = failureCode;
        AnalyzedOnUtc = utcNow;
    }

    public void MarkFileDeleted(DateTime utcNow)
    {
        FileDeletedOnUtc ??= utcNow;
    }

    private ExtractedField Attach(ExtractedField field)
    {
        field.DocumentId = Id;
        return field;
    }
}
