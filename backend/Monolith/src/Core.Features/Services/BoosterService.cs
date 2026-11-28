using Core.Abstractions.Results;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Errors.Booster;
using Microsoft.Extensions.Logging;

namespace Core.Features.Services;

public class BoosterService
{
    private readonly IBoosterApplicationRepository _repository;
    private readonly ILogger<BoosterService> _logger;

    public BoosterService(
        IBoosterApplicationRepository repository,
        ILogger<BoosterService> logger)
    {
        _repository = repository;
        _logger = logger;
    }    
    
    public async Task<ResultBase> EnsureHasActiveApplicationAsync(Guid boosterId, CancellationToken cancellationToken)
    {
        var hasActiveApplication = await _repository
            .HasActiveApplicationAsync(boosterId, cancellationToken);

        if (!hasActiveApplication)
        {
            _logger.LogWarning("Booster has no active approved application. BoosterId: {BoosterId}", boosterId);
            return BoosterErrors.HaventApprovedBoostApplication;
        }

        return ResultBase.Success();
    }

}