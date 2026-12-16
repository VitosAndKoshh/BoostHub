using Core.Abstractions.Results;
using Core.Application.Ports.Persistence.Repositories;
using Core.Application.Ports.Security;
using Core.Domain.Booster;
using Microsoft.Extensions.Logging;

namespace Core.Features.Admin.ApproveBoosterApplication;

public sealed class Handler
{
    private readonly IUserContext _userContext;
    private readonly IBoosterApplicationRepository _boosterApplicationRepository;
    private readonly ILogger<Handler> _logger;

    public Handler(
        IUserContext userContext,
        IBoosterApplicationRepository boosterApplicationRepository,
        ILogger<Handler> logger)
    {
        _userContext = userContext;
        _boosterApplicationRepository = boosterApplicationRepository;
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
            return BoosterErrors.ApplicationNotFound;
        }
        var reviewerId = _userContext.GetRequiredUserId();
        application.Approve(reviewerId);
        return ResultBase.Success();
    }
}
