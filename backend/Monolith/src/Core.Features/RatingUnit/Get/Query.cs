using Core.Application.Pagination;

namespace Core.Features.RatingUnit.Get;

public sealed record Query(PaginationOptions Pagination);