using Core.Application.Pagination;

namespace Core.Features.GamePlatform.Get;

public sealed record Query(PaginationOptions Pagination);