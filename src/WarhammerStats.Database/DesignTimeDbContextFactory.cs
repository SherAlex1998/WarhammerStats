using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WarhammerStats.Database;

public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<StatsDbContext>
{
    private const string LocalConnectionString =
        "Host=localhost;Port=5432;Database=warhammer_stats;Username=warhammer;Password=warhammer";

    public StatsDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__StatsDb") ?? LocalConnectionString;
        var options = new DbContextOptionsBuilder<StatsDbContext>().UseNpgsql(connectionString).Options;
        return new StatsDbContext(options);
    }
}
