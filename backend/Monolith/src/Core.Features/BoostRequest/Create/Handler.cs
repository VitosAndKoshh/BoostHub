using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.BoostRequest;
using Core.Domain.ValueObjects;
using Core.Domain.ValueObjects.Rating;
using Core.Features.Services;
using Microsoft.Extensions.Logging;

namespace Core.Features.BoostRequest.Create;

public sealed class Handler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBoostRequestRepository _boostRequestRepository;
    private readonly IGameRepository _gameRepository;
    private readonly CurrentUserService _currentUserService;
    private readonly ILogger<Handler> _logger;

    public Handler(
        IUnitOfWork unitOfWork,
        IBoostRequestRepository boostRequestRepository,
        IGameRepository gameRepository,
        CurrentUserService currentUserService,
        ILogger<Handler> logger)
    {
        _unitOfWork = unitOfWork;
        _boostRequestRepository = boostRequestRepository;
        _gameRepository = gameRepository;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        var customerResult = await _currentUserService.GetActiveCustomerAsync(cancellationToken);
        if (customerResult.IsFailure)
            return customerResult.Error!;

        var customer = customerResult.Value!;

        var game = await _gameRepository.GetByIdAsync(command.GameId, cancellationToken);
        if (game is null)
        {
            _logger.LogInformation(
                "Game not found while creating BoostRequest. GameId: {GameId}",
                command.GameId);
            return BoostRequestErrors.GameNotFound;
        }

        var ratingRange = RatingRange.Create(
            RatingValue.Create(command.CurrentRating, game.UnitId),
            RatingValue.Create(command.TargetRating, game.UnitId));

        var boostRequest = BoostRequestEntity.Create(
            customer.Id,
            game.Id,
            ratingRange,
            Price.Create(command.Amount),
            command.Description,
            MaxCompletionDuration.Create(
                TimeSpan.FromHours(command.MaxCompletionDurationHours)));

        await _boostRequestRepository.AddAsync(boostRequest, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResultBase.Success();
    }
}