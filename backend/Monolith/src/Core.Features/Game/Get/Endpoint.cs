using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Contracts;
using Core.Application.Pagination;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.Game.Get;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/games", async (
            [AsParameters] PaginationRequest request,
            [FromServices] IMessageBus bus,
            CancellationToken cancellationToken) =>
        {
            var query = new Query(request.ToOptions());
            var result = await bus.InvokeAsync<PagedResult<Projection>>(query, cancellationToken);
            return new PagedResponse<Projection>(result);
        })
        .AllowAnonymous()
        .WithTags("Games")
        .WithSummary("Get games")
        .WithDescription("Returns a paginated list of available games. This endpoint is publicly accessible and does not require authentication.")
        .Produces<PagedResponse<Projection>>()
        .ProducesProblem(StatusCodes.Status500InternalServerError);
    }
}