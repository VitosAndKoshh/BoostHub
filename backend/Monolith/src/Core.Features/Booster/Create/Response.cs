using Core.Domain.Enums;

namespace Core.Features.Booster.Create;

public sealed record Response(
    Guid BoosterId,
    Guid ApplicationId,
    BoosterApplicationStatus ApplicationStatus);
