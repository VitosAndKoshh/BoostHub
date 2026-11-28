using Core.Application.Pagination;

namespace Core.Features.Offer.GetMy;

public interface IGetMyQueries
{
    Task<PagedResult<Projection>> GetMyAsync(
        Guid boosterId, PaginationOptions pagination, CancellationToken cancellationToken);
}