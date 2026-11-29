using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Core.Domain.Errors.Game;
using Core.Domain.Errors.GameAccount;
using Core.Domain.Errors.GamePlatformAccount;
using Core.Domain.ValueObjects;
using Core.Features.Services;
using Microsoft.Extensions.Logging;

namespace Core.Features.GameAccount.Create;

public sealed class Handler
{
    private readonly IGamePlatformAccountRepository _gamePlatformAccountRepository;
    private readonly IGameAccountRepository _gameAccountRepository;
    private readonly IGameRepository _gameRepository;
    private readonly CurrentUserService _currentUserService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<Handler> _logger;
    
    public Handler(
        IGamePlatformAccountRepository gamePlatformAccountRepository,
        IGameAccountRepository gameAccountRepository,
        CurrentUserService currentUserService,
        IGameRepository gameRepository,
        IUnitOfWork unitOfWork,
        ILogger<Handler> logger)
    {
        _gamePlatformAccountRepository = gamePlatformAccountRepository;
        _gameAccountRepository = gameAccountRepository;
        _currentUserService = currentUserService;
        _gameRepository = gameRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        var platformAccount =
            await _gamePlatformAccountRepository.GetByIdAsync(command.PlatformAccountId, cancellationToken);
        if (platformAccount is null)
        {
            _logger.LogInformation("GamePlatformAccount not found. Id: {PlatformAccountId}", command.PlatformAccountId);
            return GamePlatformAccountErrors.NotFound;
        }

        var currentAccountResult = await _currentUserService.GetActiveAccountAsync(cancellationToken);
        if (currentAccountResult.IsFailure)
            return currentAccountResult.Error!;

        var currentAccount = currentAccountResult.Value!;

        if (currentAccount.Id != platformAccount.AccountId)
        {
            _logger.LogWarning(
                "User attempted to access another user's GamePlatformAccount. AccountId: {AccountId}, PlatformAccountId: {PlatformAccountId}",
                currentAccount.Id,
                platformAccount.Id);

            return GamePlatformAccountErrors.NotOwned;
        }

        var game = await _gameRepository.GetByIdAsync(command.GameId, cancellationToken);
        if (game is null)
        {
            _logger.LogInformation("Game not found. Id: {GameId}", command.GameId);
            return GameErrors.NotFound;
        }

        var alreadyExists = await _gameAccountRepository.ExistsAsync(
            platformAccount.Id,
            game.Id,
            cancellationToken);

        if (alreadyExists)
            return GameAccountErrors.AlreadyExists;
        
        var rating = RatingValue.Create(command.Rating, game.UnitId);
        var gameAccount = GameAccountEntity.Create(command.PlatformAccountId, command.GameId, rating);
        
        await _gameAccountRepository.AddAsync(gameAccount, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return ResultBase.Success();
    }
}