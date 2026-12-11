using Adapters.Outbound.Postgres.DbContext;
using Microsoft.EntityFrameworkCore;
using Migrations.Factories;
using Npgsql;
using Respawn;
using Respawn.Graph;
using Testcontainers.PostgreSql;
using Xunit;

namespace Testing.Infrastructure.Database;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container =
        new PostgreSqlBuilder("postgres:17-alpine")
            .WithDatabase("boosthub_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

    private NpgsqlConnection _connection = null!;
    private Respawner _respawner = null!;
    
    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(
                ConnectionString,
                npgsql => npgsql.MigrationsAssembly(
                    typeof(AppDbContextFactory).Assembly.FullName))
            .Options;

        await using var dbContext = new AppDbContext(options);

        await dbContext.Database.MigrateAsync();
        _connection = new NpgsqlConnection(ConnectionString);
        await _connection.OpenAsync();

        _respawner = await Respawner.CreateAsync(
            _connection,
            new RespawnerOptions
            {
                DbAdapter = DbAdapter.Postgres,
                SchemasToInclude = ["public"],
                TablesToIgnore =
                [
                    new Table("public", "__EFMigrationsHistory")
                ]
            });
    }

    public Task ResetDatabaseAsync()
    {
        return _respawner.ResetAsync(_connection);
    }

    public async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
        await _container.DisposeAsync();
    }
}