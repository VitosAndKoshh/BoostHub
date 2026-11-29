using Core.Application.Pagination;

namespace Core.Features.BoostRequest.Get;

public sealed class Handler
{
    private readonly IGetQueries _queries;

    public Handler(IGetQueries queries)
        => _queries = queries;

    public Task<PagedResult<Projection>> Handle(
        Query query,
        CancellationToken cancellationToken)
        => _queries.GetBoostRequestsAsync(query.Pagination, cancellationToken);
}
