using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Extensions;
using Core.Abstractions.Results;
using MapsterMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.GameAccount.Create;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/game-account", async (
            [FromServices] IMapper mapper,
            [FromServices] IMessageBus bus,
            [FromBody] Request request,
            CancellationToken cancellationToken) =>
        {
            var command = mapper.Map<Command>(request);
            var result = await bus.InvokeAsync<ResultBase>(command, cancellationToken);
            return result.ToResponse();
        });
    }
}