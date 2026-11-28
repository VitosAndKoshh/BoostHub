using Core.Application.Pagination;

namespace Core.Features.Game.Get;

public interface IGetGamesQueries
{
    Task<PagedResult<Projection>> GetGamesAsync(PaginationOptions pagination, CancellationToken cancellationToken);
}