using Core.Abstractions.Results;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Game;
using Microsoft.Extensions.Logging;

namespace Core.Features.Game.Create;

public sealed class Handler
{
    private readonly IGameRepository _gameRepository;
    private readonly ILogger<Handler> _logger;

    public Handler(
        IGameRepository gameRepository,
        ILogger<Handler> logger)
    {
        _gameRepository = gameRepository;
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

        await _gameRepository.AddAsync(game, cancellationToken);
        
        return ResultBase.Success();
    }
}