using System.Net;
using System.Net.Http.Json;
using Adapters.Outbound.Postgres.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.Auth.Register;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Register_WithValidRequest_ShouldCreateUserAccountCustomerAndWallet()
    {
        using var client = CreateAnonymousClient();
        var email = $"{Guid.NewGuid()}@boosthub.test";

        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/register",
            new { Email = email, Password = "ValidPassword123!" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AccessTokenResponse>();
        Assert.False(string.IsNullOrWhiteSpace(body?.AccessToken));

        var state = await ReadDatabaseAsync(async db => new
        {
            User = await db.Users.SingleAsync(x => x.Email == email),
            Accounts = await db.Accounts.CountAsync(),
            Customers = await db.Customers.CountAsync(),
            Wallets = await db.Wallets.CountAsync()
        });

        Assert.Equal(email, state.User.Email);
        Assert.Equal(1, state.Accounts);
        Assert.Equal(1, state.Customers);
        Assert.Equal(1, state.Wallets);
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ShouldReturnConflictAndCreateNoDuplicate()
    {
        using var client = CreateAnonymousClient();
        var email = $"{Guid.NewGuid()}@boosthub.test";
        var request = new { Email = email, Password = "ValidPassword123!" };

        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/api/v1/auth/register", request)).StatusCode);
        var response = await client.PostAsJsonAsync("/api/v1/auth/register", request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("user.already-exists", (await response.Content.ReadFromJsonAsync<ErrorResponse>())!.Code);
        Assert.Equal(1, await ReadDatabaseAsync(db => db.Users.CountAsync(x => x.Email == email)));
    }

    [Fact]
    public async Task Register_WithInvalidRequest_ShouldReturnBadRequestAndPersistNothing()
    {
        using var client = CreateAnonymousClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/register",
            new { Email = "not-an-email", Password = "123" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.Equal("validation", body!.Code);
        Assert.NotEmpty(body.Errors);
        Assert.Equal(0, await ReadDatabaseAsync(db => db.Users.CountAsync(x => x.Email == "not-an-email")));
    }

    private sealed record AccessTokenResponse(string AccessToken);
    private sealed record ErrorResponse(string Code, string Message, IReadOnlyList<ErrorDetail> Errors);
    private sealed record ErrorDetail(string Code, string Message, string? Property);
}
