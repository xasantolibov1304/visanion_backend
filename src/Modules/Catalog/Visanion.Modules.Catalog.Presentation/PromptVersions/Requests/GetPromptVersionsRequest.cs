namespace Visanion.Modules.Catalog.Presentation.PromptVersions.Requests;

using Visanion.Modules.Catalog.Domain.PromptVersions;

internal sealed record GetPromptVersionsRequest
{
    public int? First { get; init; }
    public int? Rows { get; init; }
    public string? SortField { get; init; }
    public int? SortOrder { get; init; }

    public PromptPurpose? Purpose { get; init; }
    public Guid? VisaTypeId { get; init; }
    public PromptVersionStatus? Status { get; init; }
}
