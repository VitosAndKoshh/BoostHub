using Core.Application.Pagination;

namespace Core.Features.BoostRequest.Get;

public interface IGetQueries
{
    Task<PagedResult<Projection>> GetBoostRequestsAsync(
        PaginationOptions pagination,
        CancellationToken cancellationToken);
}
