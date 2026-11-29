using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Contracts;
using Adapters.Inbound.Http.Extensions;
using Core.Abstractions.Results;
using Core.Application.Pagination;
using MapsterMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.GameAccount.My;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/game-account/my", async (
            [FromServices] IMessageBus bus,
            [AsParameters] PaginationRequest request,
            CancellationToken cancellationToken) =>
        {
            var result = await bus.InvokeAsync<ResultBase<PagedResult<Projection>>>(
                new Query(request.ToOptions()), cancellationToken);

            return result.ToResponse(
                projection => new PagedResponse<Projection>(projection));
        })
        .RequireAuthorization()
        .WithTags("Game Accounts")
        .WithName("GetMyGameAccounts")
        .WithSummary("Get the current user's game accounts")
        .WithDescription("Returns game accounts belonging to game platform accounts owned by the current user's active account.")
        .Produces<PagedResponse<Projection>>()
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}
