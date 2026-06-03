using Microsoft.Extensions.Configuration;

namespace Epoch.Infrastructure;

/// <summary>
/// Resolves the PostgreSQL connection string. Prefers an explicit
/// ConnectionStrings:DefaultConnection (set via env in production / local
/// appsettings in dev); otherwise assembles one from the individual POSTGRES_*
/// environment variables. The string is never stored literally in committed
/// config.
/// </summary>
public static class ConnectionStringFactory
{
    public static string Resolve(IConfiguration configuration)
    {
        var explicitConnection = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(explicitConnection))
        {
            // Compose folds multi-line YAML scalars with embedded newlines; strip them.
            return explicitConnection.Replace("\n", string.Empty).Replace("\r", string.Empty).Trim();
        }

        var host = configuration["POSTGRES_HOST"] ?? "localhost";
        var port = configuration["POSTGRES_PORT"] ?? "5432";
        var database = configuration["POSTGRES_DB"] ?? "epoch";
        var user = configuration["POSTGRES_USER"] ?? "epoch";
        var password = configuration["POSTGRES_PASSWORD"] ?? "epoch";

        return $"Host={host};Port={port};Database={database};Username={user};Password={password}";
    }
}
