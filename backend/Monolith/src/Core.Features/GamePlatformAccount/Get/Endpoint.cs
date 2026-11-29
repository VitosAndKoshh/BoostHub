using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Contracts;
using Core.Application.Pagination;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.GamePlatformAccount.Get;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/game-platform-accounts", async (
            [FromServices] IMessageBus bus,
            [AsParameters] PaginationRequest request,
            CancellationToken cancellationToken) =>
        {
            var query = new Query(request.ToOptions());
            var result = await bus.InvokeAsync<PagedResult<Projection>>(query, cancellationToken);
            return new PagedResponse<Projection>(result);
        })
        .RequireAuthorization()
        .WithTags("Game Platform Accounts")
        .WithSummary("Get current user's game platform accounts")
        .WithDescription(
            "Returns a paginated list of game platform accounts belonging to the currently authenticated user's active account.")
        .Produces<PagedResponse<Projection>>()
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}