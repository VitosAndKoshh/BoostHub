using Core.Abstractions.Results;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Offer;
using Core.Features.Services;

namespace Core.Features.Offer.Reject;

public sealed class Handler
{
    private readonly IOfferRepository _offerRepository;
    private readonly IBoostRequestRepository _boostRequestRepository;
    private readonly CurrentUserService _currentUserService;
    
    public Handler(
        IOfferRepository offerRepository,
        IBoostRequestRepository boostRequestRepository,
        CurrentUserService currentUserService)
    {
        _offerRepository = offerRepository;
        _boostRequestRepository = boostRequestRepository;
        _currentUserService = currentUserService;
    }

    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        var customerResult = await _currentUserService.GetActiveCustomerAsync(cancellationToken);

        if (customerResult.IsFailure)
            return customerResult.Error!;

        var customer = customerResult.Value!;

        var offer = await _offerRepository.GetByIdAsync(command.OfferId, cancellationToken);
        if (offer is null)
            return OfferErrors.NotFound;
        
        var boostRequest = await _boostRequestRepository.GetByIdAsync(offer.BoostRequestId, cancellationToken);
        if (boostRequest is null)
            return OfferErrors.InvalidBoostRequestId;

        if (boostRequest.CustomerId != customer.Id)
            return OfferErrors.NotAvailableForCustomer;

        offer.Reject();
        return ResultBase.Success();
    }
}