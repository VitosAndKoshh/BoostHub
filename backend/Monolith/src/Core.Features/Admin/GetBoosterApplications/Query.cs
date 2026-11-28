using Core.Application.Pagination;

namespace Core.Features.Admin.GetBoosterApplications;

public sealed record Query(PaginationOptions Pagination);
