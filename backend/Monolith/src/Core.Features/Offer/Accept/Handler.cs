using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Core.Domain.Errors.Offer;
using Core.Features.Services;

namespace Core.Features.Offer.Accept;

public sealed class Handler
{
    private readonly IOfferRepository _offerRepository;
    private readonly IBoostRequestRepository _boostRequestRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CurrentUserService _currentUserService;
    
    public Handler(
        IOfferRepository offerRepository,
        IBoostRequestRepository boostRequestRepository,
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        CurrentUserService currentUserService)
    {
        _offerRepository = offerRepository;
        _boostRequestRepository = boostRequestRepository;
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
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
        
        var order = OrderEntity.Create(
            offer.Id,
            customer.Id,
            offer.BoosterId,
            offer.Price,
            offer.MaxCompletionDuration
        );
        
        var offers = await _offerRepository
            .GetPendingByBoostRequestIdAsync(boostRequest.Id, cancellationToken);

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            await _orderRepository.AddAsync(order, ct);
            boostRequest.Close();
            offer.Accept();

            foreach (var expiredOffer in offers)
            {
                if (expiredOffer.Id == offer.Id) continue;
                
                expiredOffer.Expire();
            }

        }, cancellationToken);

        return ResultBase.Success();
    }
}