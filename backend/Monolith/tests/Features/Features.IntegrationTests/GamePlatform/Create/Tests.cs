using System.Net;
using System.Net.Http.Json;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Account;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.GamePlatform.Create;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Admin_can_create_game_platform_and_duplicate_is_conflict()
    {
        var admin = await CreateUserAsync(CommonAccountRole.Admin);
        using var client = CreateClient(admin);
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/api/v1/game-platform", new { platform = "Steam" })).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/v1/game-platform", new { platform = "Steam" })).StatusCode);
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.True(await db.GamePlatforms.AnyAsync(x => x.Name == "Steam" && x.Code == "steam"));
    }

    [Fact]
    public async Task Customer_cannot_create_game_platform()
    {
        var customer = await CreateUserAsync(CommonAccountRole.Customer, createCustomer: true);
        using var client = CreateClient(customer);
        Assert.Equal(HttpStatusCode.Forbidden,
            (await client.PostAsJsonAsync("/api/v1/game-platform", new { platform = "Xbox" })).StatusCode);
    }

    [Fact]
    public async Task Empty_platform_name_is_rejected()
    {
        var admin = await CreateUserAsync(CommonAccountRole.Admin);
        using var client = CreateClient(admin);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/v1/game-platform", new { platform = "" })).StatusCode);
    }
}
