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

namespace Core.Features.Auth.Login;

public sealed class Endpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("api/v1/auth/login", async (
            IMapper mapper,
            [FromServices] IMessageBus bus,
            [FromBody] Request request,
            CancellationToken cancellationToken) =>
        {
            var command = new Command(request.Email, request.Password);
            var result = await bus.InvokeAsync<ResultBase<Result>>(command, cancellationToken);
            return result.ToResponse<Result, Response>(mapper);
        })
        .WithTags("Auth")
        .WithName("Login")
        .WithSummary("Login user")
        .WithDescription(
            "Authenticates a user using an email address and password. " +
            "Returns an access token when authentication succeeds.")
        .Produces<Response>()
        .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
        .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
    }
}