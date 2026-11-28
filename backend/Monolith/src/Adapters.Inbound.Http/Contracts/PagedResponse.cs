using Core.Application.Pagination;

namespace Adapters.Inbound.Http.Contracts;

public sealed record PagedResponse<T>
{
    public PagedResponse(PagedResult<T> result)
    {
        Items = result.Items;
        TotalCount = result.TotalCount;
        Page = result.Page;
        Size = result.Size;
    }

    public IReadOnlyCollection<T> Items { get; init; }
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int Size { get; init; }

    public int TotalPages =>
        Size > 0
            ? (int)Math.Ceiling((double)TotalCount / Size)
            : 0;

    public bool HasNext => Page < TotalPages;
    public bool HasPrevious => Page > 1;
}