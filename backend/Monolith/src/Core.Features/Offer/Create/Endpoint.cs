using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Authorization;
using Adapters.Inbound.Http.Contracts;
using Adapters.Inbound.Http.Extensions;
using Core.Abstractions.Results;
using Core.Domain.Account;
using MapsterMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.Offer.Create;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/offers", async (
            [FromServices] IMapper mapper,
            [FromServices] IMessageBus bus,
            [FromBody] Request request,
            CancellationToken cancellationToken) =>
        {
            var command = mapper.Map<Command>(request);
            var result = await bus.InvokeAsync<ResultBase>(command, cancellationToken);
            return result.ToResponse();
        })
        .RequireRoles(CommonAccountRole.Booster)
        .WithTags("Offers")
        .WithName("CreateOffer")
        .WithSummary("Create an offer")
        .WithDescription("Creates an offer for a boost request using the current user's active booster account. The booster must have at least one approved and active booster application.")
        .Produces(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}