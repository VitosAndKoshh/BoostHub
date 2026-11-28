using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Domain.Entities;
using Core.Domain.Errors.BoosterApplication;
using Core.Features.Services;
using Microsoft.Extensions.Logging;

namespace Core.Features.BoosterApplication.Create;

public sealed class Handler
{
    private readonly CurrentUserService _currentUserService;
    private readonly IBoosterApplicationRepository _boosterApplicationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<Handler> _logger;
    
    public Handler(
        CurrentUserService currentUserService,
        IBoosterApplicationRepository boosterApplicationRepository,
        IUnitOfWork unitOfWork,
        ILogger<Handler> logger)
    {
        _currentUserService = currentUserService;
        _boosterApplicationRepository = boosterApplicationRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ResultBase> Handle(Command command, CancellationToken cancellationToken)
    {
        var boosterResult = await _currentUserService.GetActiveBoosterAsync(cancellationToken);
        if (boosterResult.IsFailure) return boosterResult.Error!;
        var booster = boosterResult.Value!;

        var hasActiveApplication = await _boosterApplicationRepository.PendingExistsAsync(booster.Id, cancellationToken);
        if (hasActiveApplication)
        {
            _logger.LogWarning("Booster application already exists for BoosterId {BoosterId}", booster.Id);
            return BoosterApplicationErrors.AlreadyExists;
        }
        
        var application = BoosterApplicationEntity.Create(booster.Id);
        await _boosterApplicationRepository.AddAsync(application, cancellationToken);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultBase.Success();
    }
}