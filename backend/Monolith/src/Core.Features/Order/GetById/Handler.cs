using Core.Abstractions.Results;
using Core.Domain.Errors.Order;

namespace Core.Features.Order.GetById;

public sealed class Handler
{
    private readonly IGetByIdQueries _queries;
    public Handler(IGetByIdQueries queries)
        => _queries = queries;

    public async Task<ResultBase<Projection>> Handle(Query query, CancellationToken cancellationToken)
    {
        var result = await _queries.GetByIdAsync(query.Id, cancellationToken);
        if (result is null)
            return OrderErrors.NotFound;
        
        return result;
    }
}