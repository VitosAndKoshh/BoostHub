using Core.Application.Pagination;

namespace Core.Features.BoostRequest.GetMy;

public interface IGetMyQueries
{
    Task<PagedResult<Projection>> GetMyBoostRequestsAsync(
        Guid customerId,
        PaginationOptions pagination,
        CancellationToken cancellationToken);
}
