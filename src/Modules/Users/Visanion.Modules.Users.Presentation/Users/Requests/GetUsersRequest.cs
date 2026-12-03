namespace Visanion.Modules.Users.Presentation.Users.Requests;

internal sealed record GetUsersRequest
{
    public int? First { get; init; }
    public int? Rows { get; init; }
    public string? SortField { get; init; }
    public int? SortOrder { get; init; }

    public string? Search { get; init; }
    public string? Role { get; init; }
    public bool? IsSubscriber { get; init; }
}
