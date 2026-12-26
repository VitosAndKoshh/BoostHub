using System.Net;
using System.Net.Http.Json;
using Core.Domain.Account;
using Core.Domain.Booster;
using Microsoft.EntityFrameworkCore;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Admin.ApproveBoosterApplication;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Admin_can_approve_pending_booster_application()
    {
        var booster = await CreateUserAsync(CommonAccountRole.Booster, createBooster: true);
        using var boosterClient = CreateClient(booster);
        Assert.Equal(HttpStatusCode.OK, (await boosterClient.PostAsJsonAsync("/api/v1/booster/application", new { })).StatusCode);
        var applicationId = await ReadDatabaseAsync(db => db.BoosterApplications.Where(x => x.BoosterId == booster.BoosterId).Select(x => x.Id).SingleAsync());
        var admin = await CreateUserAsync(CommonAccountRole.Admin);
        using var adminClient = CreateClient(admin);
        Assert.Equal(HttpStatusCode.OK, (await adminClient.PutAsync($"/api/v1/admin/boosters/applications/{applicationId}/approve", null)).StatusCode);
        Assert.Equal(BoosterApplicationStatus.Approved, await ReadDatabaseAsync(db => db.BoosterApplications.Where(x => x.Id == applicationId).Select(x => x.Status).SingleAsync()));
    }

    [Fact] public async Task Missing_application_is_not_found() { using var c = CreateClient(await CreateUserAsync(CommonAccountRole.Admin)); Assert.Equal(HttpStatusCode.NotFound, (await c.PutAsync($"/api/v1/admin/boosters/applications/{Guid.NewGuid()}/approve", null)).StatusCode); }
}
