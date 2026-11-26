namespace Visanion.Common.Application.Paging;

public sealed record PagedList<TItem>(IReadOnlyList<TItem> Items, int TotalCount);
