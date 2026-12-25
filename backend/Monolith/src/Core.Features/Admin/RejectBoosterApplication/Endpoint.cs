using Adapters.Inbound.Http.Abstractions;
using Adapters.Inbound.Http.Authorization;
using Adapters.Inbound.Http.Contracts;
using Adapters.Inbound.Http.Extensions;
using Core.Abstractions.Results;
using Core.Domain.Account;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Wolverine;

namespace Core.Features.Admin.RejectBoosterApplication;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("api/v1/admin/boosters/applications/{boosterApplicationId:guid}/reject", async (
            [FromServices] IMessageBus bus,
            [FromRoute] Guid boosterApplicationId,
            [FromBody] Request request,
            CancellationToken cancellationToken) =>
        {
            var result = await bus.InvokeAsync<ResultBase>(
                Mapping.ToCommand(boosterApplicationId, request), cancellationToken);
            return result.ToResponse();
        })
        .RequireRoles(CommonAccountRole.Admin)
        .WithTags("Admin")
        .WithName("RejectBoosterApplication")
        .Produces(StatusCodes.Status200OK)
        .Produces<ErrorResponse>(StatusCodes.Status401Unauthorized)
        .Produces<ErrorResponse>(StatusCodes.Status403Forbidden);
    }
}
