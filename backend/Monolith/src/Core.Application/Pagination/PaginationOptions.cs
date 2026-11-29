namespace Core.Application.Pagination;

public sealed record PaginationOptions
{
    public PaginationOptions(int page, int size)
    {
        Page = Math.Max(page, 1);
        Size = Math.Clamp(size, 1, 100);
    }

    public int Page { get; }
    public int Size { get; }
    public int Offset => (Page - 1) * Size;
}