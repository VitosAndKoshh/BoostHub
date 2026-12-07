using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Contracts;
using Adapters.Inbound.Http.Extensions;
using Core.Abstractions.Results;
using MapsterMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.Booster.Create;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/booster", async (
            [FromServices] IMessageBus bus,
            [FromBody] Request request,
            CancellationToken cancellationToken) =>
        {
            var command = Mapping.ToCommand(request);
            var result = await bus.InvokeAsync<ResultBase>(command, cancellationToken);
            return result.ToResponse();
        })
        .RequireAuthorization()
        .WithTags("Booster")
        .WithName("CreateBooster")
        .WithSummary("Create a booster profile")
        .WithDescription("Creates a booster profile and its initial pending application for the authenticated user.")
        .Produces(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
        .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}
