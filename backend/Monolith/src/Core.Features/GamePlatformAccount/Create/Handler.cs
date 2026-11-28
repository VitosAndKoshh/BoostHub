using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Core.Domain.Errors.GamePlatform;
using Core.Domain.Errors.GamePlatformAccount;
using Core.Features.Services;
using Microsoft.Extensions.Logging;

namespace Core.Features.GamePlatformAccount.Create;

public sealed class Handler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IGamePlatformRepository _gamePlatformRepository;
    private readonly IGamePlatformAccountRepository _gamePlatformAccountRepository;
    private readonly CurrentUserService _currentUserService;
    private readonly ILogger<Handler> _logger;

    public Handler(
        IUnitOfWork unitOfWork,
        IGamePlatformRepository gamePlatformRepository,
        IGamePlatformAccountRepository gamePlatformAccountRepository,
        CurrentUserService currentUserService,
        ILogger<Handler> logger)
    {
        _unitOfWork = unitOfWork;
        _gamePlatformRepository = gamePlatformRepository;
        _gamePlatformAccountRepository = gamePlatformAccountRepository;
        _currentUserService = currentUserService;
        _logger = logger; 
    }

    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        var accountResult = await _currentUserService.GetActiveAccountAsync(cancellationToken);
        if (accountResult.IsFailure)
            return accountResult.Error!;

        var account = accountResult.Value!;
        
        var accountId = account.Id;
        
        var gamePlatformExists = await _gamePlatformRepository.ExistsAsync(command.GamePlatformId, cancellationToken);
        if (!gamePlatformExists)
        {
            _logger.LogWarning("GamePlatform not found. Id: {GamePlatformId}", command.GamePlatformId);
            return GamePlatformErrors.NotFound;
        }
        
        var alreadyExists = await _gamePlatformAccountRepository
            .ExistsAsync(accountId, command.GamePlatformId, command.PlatformAccountId, cancellationToken);

        if (alreadyExists)
        {
            _logger.LogWarning("GamePlatformAccount already exists. AccountId: {AccountId}, GamePlatformId: {GamePlatformId}, PlatformAccountId: {PlatformAccountId}",
                accountId, command.GamePlatformId, command.PlatformAccountId);
            return GamePlatformAccountErrors.AlreadyExists;
        }
        
        var gamePlatformAccount = GamePlatformAccountEntity.Create(
            accountId,
            command.GamePlatformId,
            command.PlatformAccountId
        );
        
        await _gamePlatformAccountRepository.AddAsync(gamePlatformAccount, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultBase.Success();
    }
}