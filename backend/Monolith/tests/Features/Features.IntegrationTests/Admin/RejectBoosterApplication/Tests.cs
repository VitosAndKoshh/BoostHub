using System.Net;
using System.Net.Http.Json;
using Core.Domain.Account;
using Core.Domain.Booster;
using Microsoft.EntityFrameworkCore;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Admin.RejectBoosterApplication;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Admin_can_reject_pending_booster_application()
    {
        var booster = await CreateUserAsync(CommonAccountRole.Booster, createBooster: true);
        using var boosterClient = CreateClient(booster);
        Assert.Equal(HttpStatusCode.OK, (await boosterClient.PostAsJsonAsync("/api/v1/booster/application", new { })).StatusCode);
        var applicationId = await ReadDatabaseAsync(db => db.BoosterApplications.Where(x => x.BoosterId == booster.BoosterId).Select(x => x.Id).SingleAsync());
        var admin = await CreateUserAsync(CommonAccountRole.Admin);
        using var adminClient = CreateClient(admin);
        Assert.Equal(HttpStatusCode.OK, (await adminClient.PutAsJsonAsync($"/api/v1/admin/boosters/applications/{applicationId}/reject", new { rejectionReason = "Insufficient experience" })).StatusCode);
        var application = await ReadDatabaseAsync(db => db.BoosterApplications.SingleAsync(x => x.Id == applicationId));
        Assert.Equal(BoosterApplicationStatus.Rejected, application.Status);
        Assert.Equal("Insufficient experience", application.RejectionReason);
    }

    [Fact] public async Task Missing_application_is_not_found() { using var c = CreateClient(await CreateUserAsync(CommonAccountRole.Admin)); Assert.Equal(HttpStatusCode.NotFound, (await c.PutAsJsonAsync($"/api/v1/admin/boosters/applications/{Guid.NewGuid()}/reject", new { rejectionReason = "Not suitable" })).StatusCode); }
}
