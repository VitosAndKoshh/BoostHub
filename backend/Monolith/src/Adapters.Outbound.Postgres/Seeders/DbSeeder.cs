namespace Adapters.Outbound.Postgres.Seeders;

public sealed class DbSeeder
{
    private readonly RoleSeeder _roleSeeder;
    private readonly AdminSeeder _adminSeeder;
    
    public DbSeeder(
        RoleSeeder roleSeeder,
        AdminSeeder adminSeeder)
    {
        _roleSeeder = roleSeeder;
        _adminSeeder = adminSeeder;
    }
    
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await _roleSeeder.SeedAsync(cancellationToken);
        await _adminSeeder.SeedAsync(cancellationToken);
    }
}