using Core.Application.Pagination;

namespace Core.Features.Order.GetMyByBooster;

public interface IGetMyQueries
{
    Task<PagedResult<Projection>> GetMyByBoosterOrdersAsync(
        Guid id, PaginationOptions pagination, CancellationToken cancellationToken);
}