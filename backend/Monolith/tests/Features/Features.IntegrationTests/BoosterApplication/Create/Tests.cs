using System.Net;
using System.Net.Http.Json;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Account;
using Core.Domain.Booster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.BoosterApplication.Create;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Booster_can_submit_one_pending_application()
    {
        var booster = await CreateUserAsync(CommonAccountRole.Booster, createBooster: true);
        using var client = CreateClient(booster);

        var first = await client.PostAsJsonAsync("/api/v1/booster/application", new { });
        var duplicate = await client.PostAsJsonAsync("/api/v1/booster/application", new { });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(1, await db.BoosterApplications.CountAsync(x => x.BoosterId == booster.BoosterId));
        Assert.Equal(BoosterApplicationStatus.Pending,
            await db.BoosterApplications.Where(x => x.BoosterId == booster.BoosterId).Select(x => x.Status).SingleAsync());
    }
}
