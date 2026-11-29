using Core.Application.Pagination;

namespace Core.Features.Admin.GetDisputes;

public interface IGetDisputesQueries
{
    Task<PagedResult<Projection>> GetDisputesAsync(PaginationOptions pagination, CancellationToken cancellationToken);
}
