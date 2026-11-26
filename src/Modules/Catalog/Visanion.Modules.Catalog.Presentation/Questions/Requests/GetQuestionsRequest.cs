namespace Visanion.Modules.Catalog.Presentation.Questions.Requests;

internal sealed record GetQuestionsRequest
{
    public int? First { get; init; }
    public int? Rows { get; init; }
    public string? SortField { get; init; }
    public int? SortOrder { get; init; }

    public Guid? VisaTypeId { get; init; }
    public bool? IsActive { get; init; }
}
