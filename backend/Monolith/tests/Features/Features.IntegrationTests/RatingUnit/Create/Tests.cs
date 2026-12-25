using System.Net;
using System.Net.Http.Json;
using Adapters.Outbound.Postgres.DbContext;
using Core.Domain.Account;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testing.Infrastructure.Database;

namespace Features.IntegrationTests.RatingUnit.Create;

[Collection(PostgresCollection.SchemeName)]
public sealed class Tests(PostgresFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Admin_can_create_rating_unit()
    {
        var admin = await CreateUserAsync(CommonAccountRole.Admin);
        using var client = CreateClient(admin);
        var response = await client.PostAsJsonAsync("/api/v1/rating-unit", new { name = "Rank" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await using var scope = Factory.Services.CreateAsyncScope();
        Assert.True(await scope.ServiceProvider.GetRequiredService<AppDbContext>().RatingUnits.AnyAsync(x => x.Name == "Rank"));
    }

    [Fact]
    public async Task Empty_rating_unit_name_is_rejected()
    {
        var admin = await CreateUserAsync(CommonAccountRole.Admin);
        using var client = CreateClient(admin);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/v1/rating-unit", new { name = "" })).StatusCode);
    }
}
