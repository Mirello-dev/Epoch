using Epoch.Core.Import;
using Epoch.Infrastructure.Data;
using Epoch.Infrastructure.Email;
using Epoch.Infrastructure.Import;
using Epoch.Infrastructure.Jobs;
using Epoch.Infrastructure.Security;
using Epoch.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Mjml.Net;

namespace Epoch.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddEpochInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = ConnectionStringFactory.Resolve(configuration);

        services.AddDbContext<EpochDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsAssembly(typeof(EpochDbContext).Assembly.FullName)));

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IMjmlRenderer>(new MjmlRenderer());
        services.AddSingleton<RsaKeyProvider>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IEmailSender, SmtpEmailSender>();

        services.AddScoped<AuthService>();
        services.AddScoped<ApiKeyService>();
        services.AddScoped<HeartbeatService>();
        services.AddScoped<DashboardService>();
        services.AddScoped<ProfileService>();
        services.AddScoped<AccountService>();
        services.AddScoped<ExportService>();
        services.AddScoped<ImportService>();

        // Import providers are discovered as a set; register each one here and it
        // is automatically listed by the API and rendered by the web UI.
        services.AddScoped<IImportProvider, EpochImportProvider>();

        return services;
    }

    public static IServiceCollection AddEpochJobs(this IServiceCollection services)
    {
        services.AddHostedService<AggregationJob>();
        services.AddHostedService<LeaderboardJob>();
        return services;
    }
}
