using Core.Application.Pagination;

namespace Core.Features.Admin.GetBoosterApplications;

public sealed class Handler
{
    private readonly IBoosterApplicationsQueries _queries;
    
    public Handler(IBoosterApplicationsQueries queries)
        => _queries = queries;

    public async Task<PagedResult<Projection>> Handle(
        Query query,
        CancellationToken cancellationToken)
        => await _queries.GetBoosterApplicationsAsync(query.Pagination, cancellationToken);
}
