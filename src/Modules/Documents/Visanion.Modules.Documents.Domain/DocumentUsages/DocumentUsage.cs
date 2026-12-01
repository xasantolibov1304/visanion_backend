namespace Visanion.Modules.Documents.Domain.DocumentUsages;

public sealed class DocumentUsage
{
    public Guid UserId { get; set; }
    public int UploadsUsed { get; set; }
    public int ChecksUsed { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static DocumentUsage Start(Guid userId, DateTime utcNow) =>
        new()
        {
            UserId = userId,
            CreatedOnUtc = utcNow,
            UpdatedOnUtc = utcNow
        };

    public void RecordUpload(DateTime utcNow)
    {
        UploadsUsed++;
        UpdatedOnUtc = utcNow;
    }

    public void RecordCheck(DateTime utcNow)
    {
        ChecksUsed++;
        UpdatedOnUtc = utcNow;
    }

    public void ReturnUpload(DateTime utcNow)
    {
        UploadsUsed = Math.Max(UploadsUsed - 1, 0);
        UpdatedOnUtc = utcNow;
    }

    public void ReturnCheck(DateTime utcNow)
    {
        ChecksUsed = Math.Max(ChecksUsed - 1, 0);
        UpdatedOnUtc = utcNow;
    }
}
