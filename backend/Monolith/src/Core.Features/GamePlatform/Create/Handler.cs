using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Core.Domain.Errors.GamePlatform;
using Microsoft.Extensions.Logging;

namespace Core.Features.GamePlatform.Create;

public sealed class Handler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IGamePlatformRepository _gamePlatformRepository;
    private readonly ILogger<Handler> _logger;

    public Handler(
        IUnitOfWork unitOfWork,
        IGamePlatformRepository gamePlatformRepository,
        ILogger<Handler> logger)
    {
        _unitOfWork = unitOfWork;
        _gamePlatformRepository = gamePlatformRepository;
        _logger = logger;  
    }

    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        var platform = command.Platform.Trim();
        var code = platform.ToLowerInvariant();
        
        var alreadyExists = await _gamePlatformRepository.ExistsAsync(code, cancellationToken);
        if (alreadyExists)
        {
            _logger.LogWarning("Game platform already exists. Code: {Code}", code);
            return GamePlatformErrors.AlreadyExists;
        }
        
        var gamePlatform = GamePlatformEntity.Create(platform, code);
        await _gamePlatformRepository.AddAsync(gamePlatform, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return ResultBase.Success();
    }
}