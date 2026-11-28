using Core.Application.Pagination;

namespace Core.Features.GamePlatform.Get;

public interface IGamePlatformQueries
{
    Task<PagedResult<Projection>> GetGamePlatformsAsync(PaginationOptions pagination, CancellationToken cancellationToken);
}