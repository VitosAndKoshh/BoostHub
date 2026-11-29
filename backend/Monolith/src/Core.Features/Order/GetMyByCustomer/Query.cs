using Core.Application.Pagination;

namespace Core.Features.Order.GetMyByCustomer;

public sealed record Query(PaginationOptions Pagination);