using System.Net;
using Core.Domain.Account;
using Testing.Infrastructure.Database;
namespace Features.IntegrationTests.Admin.GetBoosterApplications;
[Collection(PostgresCollection.SchemeName)] public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact] public async Task Admin_can_list_booster_applications() { using var c = CreateClient(await CreateUserAsync(CommonAccountRole.Admin)); Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/api/v1/admin/boosters/applications?page=1&size=20")).StatusCode); }
}
