using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Core.Domain.Errors.Game;
using Microsoft.Extensions.Logging;

namespace Core.Features.Game.Create;

public sealed class Handler
{
    private readonly IGameRepository _gameRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<Handler> _logger;

    public Handler(
        IGameRepository gameRepository,
        IUnitOfWork unitOfWork,
        ILogger<Handler> logger)
    {
        _gameRepository = gameRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;   
    }

    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        var name = command.Name.Trim();
        var code = name
            .ToLowerInvariant();
        var alreadyExists = await _gameRepository.ExistsAsync(code, cancellationToken);
        if (alreadyExists)
        {
            _logger.LogWarning("Game already exists. Code: {Code}", code);
            return GameErrors.AlreadyExists;
        }
        
        var game = GameEntity.Create(code, name, command.UnitId);

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            await _gameRepository.AddAsync(game, ct);
        }, cancellationToken);
        
        return ResultBase.Success();
    }
}