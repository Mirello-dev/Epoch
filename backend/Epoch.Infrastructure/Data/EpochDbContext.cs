using System.Text;
using Epoch.Core.Common;
using Epoch.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Data;

public class EpochDbContext(DbContextOptions<EpochDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<ApiKey> ApiKeys => Set<ApiKey>();
    public DbSet<Heartbeat> Heartbeats => Set<Heartbeat>();
    public DbSet<DailyStat> DailyStats => Set<DailyStat>();
    public DbSet<HourlyStat> HourlyStats => Set<HourlyStat>();
    public DbSet<LeaderboardEntry> LeaderboardCache => Set<LeaderboardEntry>();
    public DbSet<AggregationState> AggregationStates => Set<AggregationState>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Email).HasMaxLength(FieldLimits.Email).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.PasswordHash).HasMaxLength(200).IsRequired();
            e.Property(x => x.VerificationCode).HasMaxLength(FieldLimits.VerificationCode);
            e.Property(x => x.PreferredLanguage).HasMaxLength(FieldLimits.Language2Letter).HasDefaultValue("en");
            e.Property(x => x.PreferredTheme).HasMaxLength(FieldLimits.Theme).HasDefaultValue("system");
            e.Property(x => x.TimeZone).HasMaxLength(FieldLimits.TimeZone).HasDefaultValue("UTC");
            e.Property(x => x.ShowOnLeaderboard).HasDefaultValue(true);
        });

        b.Entity<RefreshToken>(e =>
        {
            e.ToTable("refresh_tokens");
            e.HasKey(x => x.Id);
            e.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
            e.HasIndex(x => x.TokenHash);
            e.HasOne(x => x.User).WithMany(u => u.RefreshTokens)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<ApiKey>(e =>
        {
            e.ToTable("api_keys");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(FieldLimits.ApiKeyName).IsRequired();
            e.Property(x => x.KeyHash).HasMaxLength(128).IsRequired();
            e.HasIndex(x => x.KeyHash).IsUnique();
            e.HasOne(x => x.User).WithMany(u => u.ApiKeys)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Heartbeat>(e =>
        {
            e.ToTable("heartbeats");
            // Composite key required because the timestamp column becomes the
            // hypertable partition key and must be part of the primary key.
            e.HasKey(x => new { x.Id, x.Timestamp });
            e.Property(x => x.Ide).HasMaxLength(FieldLimits.Ide).IsRequired();
            e.Property(x => x.Os).HasMaxLength(FieldLimits.Os).IsRequired();
            e.Property(x => x.Project).HasMaxLength(FieldLimits.Project).IsRequired();
            e.Property(x => x.Language).HasMaxLength(FieldLimits.Language).IsRequired();
            e.Property(x => x.File).HasMaxLength(FieldLimits.File).IsRequired();
            e.HasIndex(x => new { x.UserId, x.Timestamp });
            e.HasIndex(x => x.Timestamp);
            e.HasOne(x => x.User).WithMany(u => u.Heartbeats)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<DailyStat>(e =>
        {
            e.ToTable("daily_stats");
            e.HasKey(x => x.Id);
            e.Property(x => x.Project).HasMaxLength(FieldLimits.Project).IsRequired();
            e.Property(x => x.Language).HasMaxLength(FieldLimits.Language).IsRequired();
            e.Property(x => x.Ide).HasMaxLength(FieldLimits.Ide).IsRequired();
            e.Property(x => x.Os).HasMaxLength(FieldLimits.Os).IsRequired();
            e.HasIndex(x => new { x.UserId, x.Date, x.Project, x.Language, x.Ide, x.Os }).IsUnique();
        });

        b.Entity<HourlyStat>(e =>
        {
            e.ToTable("hourly_stats");
            e.HasKey(x => x.Id);
            e.Property(x => x.Project).HasMaxLength(FieldLimits.Project).IsRequired();
            e.Property(x => x.Language).HasMaxLength(FieldLimits.Language).IsRequired();
            e.HasIndex(x => new { x.UserId, x.Hour, x.Project, x.Language }).IsUnique();
        });

        // The leaderboard_cache table is introduced by the AddLeaderboardCache
        // migration. The toggle lets the InitialSchema migration be generated
        // without it while keeping the entity mapped at runtime.
        if (Environment.GetEnvironmentVariable("EPOCH_EXCLUDE_LEADERBOARD") == "1")
        {
            b.Ignore<LeaderboardEntry>();
        }
        else
        {
            b.Entity<LeaderboardEntry>(e =>
            {
                e.ToTable("leaderboard_cache");
                e.HasKey(x => x.UserId);
            });
        }

        b.Entity<AggregationState>(e =>
        {
            e.ToTable("aggregation_state");
            e.HasKey(x => x.Id);
        });

        ApplySnakeCaseColumns(b);
    }

    private static void ApplySnakeCaseColumns(ModelBuilder b)
    {
        foreach (var entity in b.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.Name));
            }
        }
    }

    private static string ToSnakeCase(string name)
    {
        var sb = new StringBuilder(name.Length + 8);
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c) && i > 0 && !char.IsUpper(name[i - 1]))
            {
                sb.Append('_');
            }

            sb.Append(char.ToLowerInvariant(c));
        }

        return sb.ToString();
    }
}
