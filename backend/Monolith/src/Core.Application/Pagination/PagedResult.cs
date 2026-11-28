namespace Core.Application.Pagination;

public sealed record PagedResult<T>
{
    public PagedResult(IReadOnlyCollection<T> items, int totalCount, int page, int size)
    {
        Items = items;
        TotalCount = totalCount;
        Page = page;
        Size = size;
    }
        
    public IReadOnlyCollection<T> Items { get; }
    public int TotalCount { get; }
    public int Page { get; }
    public int Size { get; }
}