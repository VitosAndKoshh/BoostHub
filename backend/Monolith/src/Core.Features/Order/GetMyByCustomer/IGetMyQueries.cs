using Core.Application.Pagination;

namespace Core.Features.Order.GetMyByCustomer;

public interface IGetMyQueries
{
    Task<PagedResult<Projection>> GetMyByCustomerOrdersAsync(
        Guid id, PaginationOptions pagination, CancellationToken cancellationToken);
}