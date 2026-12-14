using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Offer;
using Core.Domain.ValueObjects;
using Core.Features.Services;
using Microsoft.Extensions.Logging;

namespace Core.Features.Offer.Create;

public sealed class Handler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly CurrentUserService _currentUserService;
    private readonly BoosterService _boosterService;
    private readonly IOfferRepository _offerRepository;
    private readonly ILogger<Handler> _logger;
    
    public Handler(
        IUnitOfWork unitOfWork,
        CurrentUserService currentUserService,
        BoosterService boosterService,
        IOfferRepository offerRepository,
        ILogger<Handler> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _boosterService = boosterService;
        _offerRepository = offerRepository;
        _logger = logger;
    }

    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        var boosterResult = await _currentUserService.GetActiveBoosterAsync(cancellationToken);
        if (boosterResult.IsFailure)
        {
            _logger.LogWarning(
                "Failed to create offer: current user has no active booster account. Error: {ErrorCode}",
                boosterResult.Error!.Code.Value);

            return boosterResult.Error;
        }
        var booster = boosterResult.Value!;
        
        var applicationResult = await _boosterService
            .EnsureHasActiveApplicationAsync(booster.Id, cancellationToken);

        if (applicationResult.IsFailure)
        {
            _logger.LogWarning(
                "Failed to create offer: booster has no active approved application. BoosterId: {BoosterId}, Error: {ErrorCode}",
                booster.Id,
                applicationResult.Error!.Code.Value);

            return applicationResult.Error;
        }
        
        var price = Price.Create(command.PriceAmount);
        var timeSpan = TimeSpan.FromMinutes(command.MaxCompletionDuration);
        var maxCompletionDuration = MaxCompletionDuration.Create(timeSpan);
        
        var offer = OfferEntity.Create(
            boostRequestId: command.BoostRequestId,
            boosterId: booster.Id,
            price: price,
            description: command.Description,
            maxCompletionDuration: maxCompletionDuration);
        
        await _offerRepository.AddAsync(offer, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return ResultBase.Success();
    }
}