namespace Core.Features.Admin.RejectBoosterApplication;

public sealed record Command(Guid BoosterApplicationId, string RejectionReason);
