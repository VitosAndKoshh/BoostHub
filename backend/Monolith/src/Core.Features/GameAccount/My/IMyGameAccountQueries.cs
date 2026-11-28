using Core.Application.Pagination;

namespace Core.Features.GameAccount.My;

public interface IMyGameAccountQueries
{
    Task<PagedResult<Projection>> GetMyGameAccountsAsync(
        Guid accountId,
        PaginationOptions pagination,
        CancellationToken cancellationToken);
}
