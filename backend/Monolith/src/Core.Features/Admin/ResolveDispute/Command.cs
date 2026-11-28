using Core.Domain.Enums;

namespace Core.Features.Admin.ResolveDispute;

public sealed record Command(Guid OrderId, DisputeResolution Resolution);
