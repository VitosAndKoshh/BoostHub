using Core.Application.Pagination;

namespace Core.Features.Offer.GetByBoostRequest;

public sealed record Query(Guid BoostRequestId, PaginationOptions Pagination);