using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Errors.Offer;
using Core.Features.Services;

namespace Core.Features.Offer.Withdraw;

public sealed class Handler
{
    private readonly IOfferRepository _offerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CurrentUserService _currentUserService;
    
    public Handler(
        IOfferRepository offerRepository,
        IUnitOfWork unitOfWork,
        CurrentUserService currentUserService)
    {
        _offerRepository = offerRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        var boosterResult = await _currentUserService.GetActiveBoosterAsync(cancellationToken);

        if (boosterResult.IsFailure)
            return boosterResult.Error!;

        var booster = boosterResult.Value!;

        var offer = await _offerRepository.GetByIdAsync(command.OfferId, cancellationToken);
        if (offer is null)
            return OfferErrors.NotFound;

        if (offer.BoosterId != booster.Id)
            return OfferErrors.NotAvailableForBooster;

        offer.Withdraw();
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultBase.Success();
    }
}