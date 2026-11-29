using Core.Application.Pagination;

namespace Core.Features.BoostRequest.Get;

public sealed record Query(PaginationOptions Pagination);
