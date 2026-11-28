using Core.Application.Pagination;

namespace Core.Features.GamePlatformAccount.Get;

public interface IGamePlatformAccountQueries
{
    Task<PagedResult<Projection>> GetGamePlatformAccountsAsync(
        PaginationOptions pagination, CancellationToken cancellationToken);
}