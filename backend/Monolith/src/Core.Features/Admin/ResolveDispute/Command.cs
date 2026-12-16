using Core.Domain.Order;

namespace Core.Features.Admin.ResolveDispute;

public sealed record Command(Guid OrderId, OrderDisputeResolution Resolution);
