namespace Core.Features.Order.DisputeByBooster;

public sealed record Command(Guid OrderId, string Reason);
