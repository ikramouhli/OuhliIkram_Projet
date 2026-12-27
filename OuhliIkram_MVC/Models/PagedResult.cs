namespace OuhliIkram_MVC.Models;

/// <summary>
/// Résultat paginé générique.
/// </summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = new List<T>();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public string? Search { get; init; }

    public int TotalPages => PageSize <= 0 ? 1 : Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

    public static PagedResult<T> Create(IReadOnlyList<T> items, int page, int pageSize, int totalCount, string? search)
        => new() { Items = items, Page = page, PageSize = pageSize, TotalCount = totalCount, Search = search };
}
