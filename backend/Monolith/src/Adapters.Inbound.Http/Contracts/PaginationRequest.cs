using Core.Application.Pagination;

namespace Adapters.Inbound.Http.Contracts;

public sealed record PaginationRequest(int Page = 1, int Size = 20)
{   
    public PaginationOptions ToOptions()
        => new(Page, Size);
}