using Core.Abstractions.Results;
using Core.Application.Pagination;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Errors.Offer;
using Core.Features.Services;

namespace Core.Features.Offer.GetByBoostRequest;

public sealed class Handler
{
    private readonly IGetByBoostRequestQueries _getByBoostRequestQueries;
    private readonly IBoostRequestRepository _boostRequestRepository;
    private readonly CurrentUserService _currentUserService;

    public Handler(
        IGetByBoostRequestQueries getByBoostRequestQueries,
        IBoostRequestRepository boostRequestRepository,
        CurrentUserService currentUserService)
    {
        _getByBoostRequestQueries = getByBoostRequestQueries;
        _boostRequestRepository = boostRequestRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ResultBase<PagedResult<Projection>>> Handle(Query query, CancellationToken cancellationToken)
    {
        var customerResult = await _currentUserService.GetActiveCustomerAsync(cancellationToken);
        if (customerResult.IsFailure)
            return customerResult.Error!;
        
        var isOwner = await _boostRequestRepository
            .IsOwnedByCustomerAsync(
                query.BoostRequestId,
                customerResult.Value!.Id,
                cancellationToken);

        if (!isOwner)
            return OfferErrors.NotAvailableForCustomer;
        
        return await _getByBoostRequestQueries
            .GetByBoostRequestAsync(query.BoostRequestId, query.Pagination, cancellationToken);
    }
}