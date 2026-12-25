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

namespace Core.Features.RatingUnit.Create;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/rating-unit", async (
            [FromServices] IMapper mapper,
            [FromServices] IMessageBus bus,
            [FromBody] Request request,
            CancellationToken cancellationToken) =>
        {
            var command = mapper.Map<Command>(request);
            var result = await bus.InvokeAsync<ResultBase>(command, cancellationToken);
            return result.ToResponse();
        })
        .RequireRoles(CommonAccountRole.Admin)
        .WithTags("Rating Units")
        .WithSummary("Create a rating unit")
        .WithDescription("Creates a new rating unit. Only users with the Admin role are authorized to access this endpoint.")
        .Produces(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status500InternalServerError);
    }
}