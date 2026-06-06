using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Epoch.Infrastructure.Data;

/// <summary>
/// Used only by the EF Core CLI to create the context when adding migrations or
/// updating the database. The connection string is irrelevant for generating
/// migrations and defaults to the local dev database otherwise.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EpochDbContext>
{
    public EpochDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=epoch;Username=epoch;Password=epoch";

        var options = new DbContextOptionsBuilder<EpochDbContext>()
            .UseNpgsql(connection, npgsql =>
                npgsql.MigrationsAssembly(typeof(EpochDbContext).Assembly.FullName))
            .Options;

        return new EpochDbContext(options);
    }
}
