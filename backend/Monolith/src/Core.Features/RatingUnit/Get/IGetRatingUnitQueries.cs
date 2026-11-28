using Core.Application.Pagination;

namespace Core.Features.RatingUnit.Get;

public interface IGetRatingUnitQueries
{
    Task<PagedResult<Projection>> GetRatingUnitsAsync(
        PaginationOptions pagination, CancellationToken cancellationToken);
}