using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Contracts;
using Core.Application.Pagination;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.BoostRequest.Get;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/boost-requests", async (
            [FromServices] IMessageBus bus,
            [AsParameters] PaginationRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await bus.InvokeAsync<PagedResult<Projection>>(
                new Query(request.ToOptions()), cancellationToken);
            return new PagedResponse<Projection>(result);
        })
        .RequireAuthorization()
        .WithTags("Boost Requests")
        .WithName("GetBoostRequests")
        .WithSummary("Get boost requests")
        .Produces<PagedResponse<Projection>>()
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}
