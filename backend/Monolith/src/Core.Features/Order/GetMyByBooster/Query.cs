using Core.Application.Pagination;

namespace Core.Features.Order.GetMyByBooster;

public sealed record Query(PaginationOptions Pagination);