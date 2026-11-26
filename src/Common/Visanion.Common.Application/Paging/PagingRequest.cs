namespace Visanion.Common.Application.Paging;

using System.Reflection;
using System.Text.Json;

public sealed record PagingRequest<TResponse>
{
    public const int MaxRows = 100;

    private const string Ascending = "ASC";
    private const string Descending = "DESC";

    private static readonly string[] SortableColumns =
    [
        .. typeof(TResponse)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(property => JsonNamingPolicy.SnakeCaseLower.ConvertName(property.Name))
    ];

    public PagingRequest(int first, int rows, string? sortField, int sortOrder)
    {
        First = Math.Max(first, 0);
        Rows = Math.Clamp(rows, 1, MaxRows);
        SortBy = ResolveSortColumn(sortField);
        SortDirection = sortOrder < 0 ? Descending : Ascending;
    }

    public int First { get; }

    public int Rows { get; }

    public string SortBy { get; }

    public string SortDirection { get; }

    private static string ResolveSortColumn(string? sortField)
    {
        if (SortableColumns.Length == 0)
        {
            throw new InvalidOperationException($"{typeof(TResponse).Name} has no public properties to sort by");
        }

        if (string.IsNullOrWhiteSpace(sortField))
        {
            return SortableColumns[0];
        }

        var column = JsonNamingPolicy.SnakeCaseLower.ConvertName(sortField.Trim());

        return SortableColumns.Contains(column, StringComparer.Ordinal) ? column : SortableColumns[0];
    }
}
