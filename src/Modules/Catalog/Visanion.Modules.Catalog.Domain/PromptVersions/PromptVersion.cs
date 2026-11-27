namespace Visanion.Modules.Catalog.Domain.PromptVersions;

using Visanion.Common.Domain;

public sealed class PromptVersion
{
    public Guid Id { get; set; }
    public PromptPurpose Purpose { get; set; }
    public Guid VisaTypeId { get; set; }
    public int Version { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public PromptVersionStatus Status { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }
    public DateTime? ActivatedOnUtc { get; set; }
    public DateTime? RetiredOnUtc { get; set; }

    public static PromptVersion Draft(
        PromptPurpose purpose,
        Guid visaTypeId,
        int version,
        string text,
        string description,
        DateTime utcNow) =>
        new()
        {
            Id = Guid.NewGuid(),
            Purpose = purpose,
            VisaTypeId = visaTypeId,
            Version = version,
            Text = text,
            Description = description,
            Status = PromptVersionStatus.Draft,
            CreatedOnUtc = utcNow,
            UpdatedOnUtc = utcNow
        };

    public Result Edit(string text, string description, DateTime utcNow)
    {
        if (Status != PromptVersionStatus.Draft)
        {
            return Result.Failure(PromptVersionErrors.NotDraft);
        }

        Text = text;
        Description = description;
        UpdatedOnUtc = utcNow;

        return Result.Success();
    }

    public Result EnsureDeletable() =>
        Status == PromptVersionStatus.Draft ? Result.Success() : Result.Failure(PromptVersionErrors.NotDeletable);

    public Result Activate(DateTime utcNow)
    {
        if (Status == PromptVersionStatus.Active)
        {
            return Result.Failure(PromptVersionErrors.AlreadyActive);
        }

        Status = PromptVersionStatus.Active;
        ActivatedOnUtc = utcNow;
        RetiredOnUtc = null;
        UpdatedOnUtc = utcNow;

        return Result.Success();
    }

    public void Retire(DateTime utcNow)
    {
        if (Status != PromptVersionStatus.Active)
        {
            return;
        }

        Status = PromptVersionStatus.Retired;
        RetiredOnUtc = utcNow;
        UpdatedOnUtc = utcNow;
    }
}
