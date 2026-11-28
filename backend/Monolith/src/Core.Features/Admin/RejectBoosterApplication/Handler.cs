using Core.Abstractions.Results;
using Core.Application.Ports.Persistence;
using Core.Application.Ports.Persistence.Repositories;
using Core.Application.Ports.Security;
using Core.Domain.Errors.BoosterApplication;
using Microsoft.Extensions.Logging;

namespace Core.Features.Admin.RejectBoosterApplication;

public sealed class Handler
{
    private readonly IUserContext _userContext;
    private readonly IBoosterRepository _boosterRepository;
    private readonly IBoosterApplicationRepository _boosterApplicationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<Handler> _logger;

    public Handler(
        IUserContext userContext,
        IBoosterRepository boosterRepository,
        IBoosterApplicationRepository boosterApplicationRepository,
        IUnitOfWork unitOfWork,
        ILogger<Handler> logger)
    {
        _userContext = userContext;
        _boosterRepository = boosterRepository;
        _boosterApplicationRepository = boosterApplicationRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ResultBase> Handle(
        Command command,
        CancellationToken cancellationToken)
    {
        var application = await _boosterApplicationRepository.GetByIdAsync(
            command.BoosterApplicationId,
            cancellationToken);

        if (application is null)
        {
            _logger.LogWarning(
                "Booster application not found. Id: {ApplicationId}",
                command.BoosterApplicationId);

            return BoosterApplicationErrors.NotFound;
        }

        var reviewerId = _userContext.GetRequiredUserId();

        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
        {
            application.Reject(reviewerId, command.RejectionReason);

            var rejectedCount = await _boosterApplicationRepository
                .GetRejectedApplicationsCountAsync(application.BoosterId, ct);

            if (rejectedCount + 1 >= 3)
            {
                var booster = await _boosterRepository.GetByIdAsync(
                    application.BoosterId,
                    ct);

                if (booster is null)
                    throw new InvalidOperationException(
                        $"Booster {application.BoosterId} was not found.");

                booster.Ban();

                _logger.LogWarning(
                    "Booster banned after reaching the rejection limit. BoosterId: {BoosterId}, RejectedApplicationsCount: {RejectedCount}",
                    booster.Id,
                    rejectedCount);
            }
        }, cancellationToken);

        return ResultBase.Success();
    }
}
