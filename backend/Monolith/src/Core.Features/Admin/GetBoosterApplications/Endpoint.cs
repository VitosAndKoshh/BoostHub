using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Authorization;
using Adapters.Inbound.Http.Contracts;
using Core.Application.Pagination;
using Core.Domain.Account;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.Admin.GetBoosterApplications;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/admin/boosters/applications", async (
            [FromServices] IMessageBus bus,
            [AsParameters] PaginationRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await bus.InvokeAsync<PagedResult<Projection>>(
                Mapping.ToQuery(request), cancellationToken);
            return new PagedResponse<Projection>(result);
        })
        .RequireRoles(CommonAccountRole.Admin)
        .WithTags("Admin")
        .WithName("GetBoosterApplications")
        .Produces<PagedResponse<Projection>>()
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);
    }
}
