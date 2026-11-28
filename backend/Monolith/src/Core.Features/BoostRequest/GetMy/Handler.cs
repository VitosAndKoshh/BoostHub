using Core.Abstractions.Results;
using Core.Application.Pagination;
using Core.Features.Services;

namespace Core.Features.BoostRequest.GetMy;

public sealed class Handler
{
    private readonly IGetMyQueries _queries;
    private readonly CurrentUserService _currentUserService;

    public Handler(
        IGetMyQueries queries,
        CurrentUserService currentUserService)
    {
        _queries = queries;
        _currentUserService = currentUserService;
    }

    public async Task<ResultBase<PagedResult<Projection>>> Handle(
        Query query,
        CancellationToken cancellationToken)
    {
        var customerResult = await _currentUserService.GetActiveCustomerAsync(cancellationToken);
        if (customerResult.IsFailure)
            return customerResult.Error!;

        return await _queries.GetMyBoostRequestsAsync(
            customerResult.Value!.Id,
            query.Pagination,
            cancellationToken);
    }
}
