using System.Net;
using System.Net.Http.Json;
using Core.Domain.Account;
using Core.Domain.User;
using Microsoft.EntityFrameworkCore;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.Auth.Login;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Login_WithRegisteredCredentials_ShouldReturnAccessToken()
    {
        using var client = CreateAnonymousClient();
        var email = $"{Guid.NewGuid()}@boosthub.test";
        var password = "ValidPassword123!";
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync(
            "/api/v1/auth/register", new { Email = email, Password = password })).StatusCode);

        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/login", new { Email = email, Password = password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AccessTokenResponse>();
        Assert.False(string.IsNullOrWhiteSpace(body?.AccessToken));
    }

    [Fact]
    public async Task Login_WithUnknownEmail_ShouldReturnNotFound()
    {
        using var client = CreateAnonymousClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new { Email = "missing@boosthub.test", Password = "ValidPassword123!" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("user.not-found", (await response.Content.ReadFromJsonAsync<ErrorResponse>())!.Code);
    }

    [Fact]
    public async Task Login_WithInvalidRequest_ShouldReturnBadRequest()
    {
        using var client = CreateAnonymousClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new { Email = "invalid", Password = "123" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("validation", (await response.Content.ReadFromJsonAsync<ErrorResponse>())!.Code);
    }

    private sealed record AccessTokenResponse(string AccessToken);
    private sealed record ErrorResponse(string Code, string Message, IReadOnlyList<ErrorDetail> Errors);
    private sealed record ErrorDetail(string Code, string Message, string? Property);
}
