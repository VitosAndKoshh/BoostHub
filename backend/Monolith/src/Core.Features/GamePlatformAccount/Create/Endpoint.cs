using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Contracts;
using Adapters.Inbound.Http.Extensions;
using Core.Abstractions.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.GamePlatformAccount.Create;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/game-platform-account", async (
                [FromServices] IMessageBus bus,
                [FromBody] Request request,
                CancellationToken cancellationToken) =>
            {
                var command = Mapping.ToCommand(request);
                var result = await bus.InvokeAsync<ResultBase>(command, cancellationToken);
                return result.ToResponse();
            })
            .RequireAuthorization()
            .WithTags("Game Platform Accounts")
            .WithSummary("Add a game platform account")
            .WithDescription(
                "Adds a game platform account to the currently authenticated user's active account. " +
                "The account must not already be registered.")
            .Produces(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status409Conflict)
            .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}