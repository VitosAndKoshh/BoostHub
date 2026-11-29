using Core.Abstractions.Results;
using Core.Domain.Errors.BoostRequest;

namespace Core.Features.BoostRequest.GetById;

public sealed class Handler
{
    private readonly IGetByIdQueries _queries;

    public Handler(IGetByIdQueries queries)
        => _queries = queries;

    public async Task<ResultBase<Projection>> Handle(
        Query query,
        CancellationToken cancellationToken)
    {
        var projection = await _queries.GetBoostRequestByIdAsync(
            query.BoostRequestId,
            cancellationToken);

        if (projection is null)
            return BoostRequestErrors.NotFound;
        return projection;
    }
}
