using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Contracts;
using Adapters.Inbound.Http.Extensions;
using Core.Abstractions.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.BoostRequest.GetById;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("api/v1/boost-requests/{boostRequestId:guid}", async (
            [FromServices] IMessageBus bus,
            [FromRoute] Guid boostRequestId,
            CancellationToken cancellationToken) =>
        {
            var result = await bus.InvokeAsync<ResultBase<Projection>>(
                new Query(boostRequestId), cancellationToken);
            return result.ToResponse();
        })
        .RequireAuthorization()
        .WithTags("Boost Requests")
        .WithName("GetBoostRequestById")
        .WithSummary("Get a boost request")
        .Produces<Projection>()
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status404NotFound);
    }
}
