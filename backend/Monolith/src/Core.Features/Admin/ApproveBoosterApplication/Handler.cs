using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Application.Ports.Security;
using Core.Domain.Errors.Booster;
using Core.Domain.Errors.BoosterApplication;
using Microsoft.Extensions.Logging;

namespace Core.Features.Admin.ApproveBoosterApplication;

public sealed class Handler
{
    private readonly IUserContext _userContext;
    private readonly IBoosterApplicationRepository _boosterApplicationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<Handler> _logger;

    public Handler(
        IUserContext userContext,
        IBoosterApplicationRepository boosterApplicationRepository,
        IUnitOfWork unitOfWork,
        ILogger<Handler> logger)
    {
        _userContext = userContext;
        _boosterApplicationRepository = boosterApplicationRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ResultBase> Handle(
        Command command,
        CancellationToken cancellationToken)
    {
        var application = await _boosterApplicationRepository.GetByIdAsync(command.BoosterApplicationId, cancellationToken);
        if (application is null)
        {
            _logger.LogWarning("Booster application not found. Id: {Id}", command.BoosterApplicationId);
            return BoosterApplicationErrors.NotFound;
        }
        var reviewerId = _userContext.GetRequiredUserId();
        application.Approve(reviewerId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ResultBase.Success();
    }
}
