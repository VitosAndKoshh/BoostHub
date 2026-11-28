using Core.Application.Pagination;

namespace Core.Features.Admin.GetBoosterApplications;

public interface IBoosterApplicationsQueries
{
    Task<PagedResult<Projection>> GetBoosterApplicationsAsync(
        PaginationOptions pagination, CancellationToken cancellationToken);
}