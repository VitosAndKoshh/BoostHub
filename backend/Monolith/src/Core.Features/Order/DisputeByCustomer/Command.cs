namespace Core.Features.Order.DisputeByCustomer;

public sealed record Command(Guid OrderId, string Reason);
