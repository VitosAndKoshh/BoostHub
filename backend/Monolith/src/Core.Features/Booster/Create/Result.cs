using Core.Domain.Enums;

namespace Core.Features.Booster.Create;

public sealed record Result(
    Guid BoosterId,
    Guid ApplicationId,
    BoosterApplicationStatus ApplicationStatus);
