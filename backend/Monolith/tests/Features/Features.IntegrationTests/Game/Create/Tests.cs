using System.Net;
using System.Net.Http.Json;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Account;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.Game.Create;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Admin_can_create_game_and_duplicate_is_conflict()
    {
        var admin = await CreateUserAsync(CommonAccountRole.Admin);
        var unit = await CreateRatingUnitAsync();
        using var client = CreateClient(admin);

        var first = await client.PostAsJsonAsync("/api/v1/games", new { name = "Elden Ring", unitId = unit.Id });
        var duplicate = await client.PostAsJsonAsync("/api/v1/games", new { name = "Elden Ring", unitId = unit.Id });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(1, await db.Games.CountAsync(x => x.Code == "elden ring"));
    }

    [Fact]
    public async Task Empty_game_name_is_rejected_without_persistence()
    {
        var admin = await CreateUserAsync(CommonAccountRole.Admin);
        var unit = await CreateRatingUnitAsync();
        using var client = CreateClient(admin);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/v1/games", new { name = "", unitId = unit.Id })).StatusCode);
        Assert.False(await ReadDatabaseAsync(db => db.Games.AnyAsync(x => x.UnitId == unit.Id)));
    }
}
