using Core.Application.Pagination;

namespace Core.Features.Offer.GetByBoostRequest;

public interface IGetByBoostRequestQueries
{
    Task<PagedResult<Projection>> GetByBoostRequestAsync(
        Guid boostRequestId, PaginationOptions pagination, CancellationToken cancellationToken);
}