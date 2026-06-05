using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Epoch.Core.Dtos;
using Epoch.Infrastructure.Data;
using Epoch.Infrastructure.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Epoch.Tests.Integration;

public class ExportTests(DatabaseFixture fixture) : IntegrationTestBase(fixture)
{
    private async Task SeedAggregatedDataAsync(HttpClient authed)
    {
        var created = await authed.PostAsJsonAsync("/api/settings/api-keys", new CreateApiKeyRequest("k", null), Json);
        var key = (await ReadEnvelopeAsync<CreatedApiKeyResponse>(created))!.Data!.Key;

        var hbClient = CreateClient();
        hbClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        // Coding time is derived from the gap between consecutive heartbeats, not
        // from the reported duration (999 is ignored). Two pings 120s apart in the
        // same project/language therefore aggregate to exactly 120 seconds.
        var now = DateTimeOffset.UtcNow;
        await hbClient.PostAsJsonAsync("/api/v1/heartbeat",
            new HeartbeatRequest(now.AddSeconds(-120), "Rider", "Linux", "epoch", "C#", "f.cs", 999), Json);
        await hbClient.PostAsJsonAsync("/api/v1/heartbeat",
            new HeartbeatRequest(now, "Rider", "Linux", "epoch", "C#", "f.cs", 999), Json);

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EpochDbContext>();
        await AggregationRunner.RunOnceAsync(db);
    }

    [Fact]
    public async Task Export_json_returns_valid_array_with_expected_fields()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);
        await SeedAggregatedDataAsync(authed);

        var response = await authed.GetAsync("/api/export?format=json");
        response.EnsureSuccessStatusCode();
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        var json = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        Assert.Equal(JsonValueKind.Array, doc.RootElement.ValueKind);

        var first = doc.RootElement[0];
        Assert.Equal("epoch", first.GetProperty("project").GetString());
        Assert.Equal("C#", first.GetProperty("language").GetString());
        Assert.Equal(120, first.GetProperty("total_seconds").GetInt64());
    }

    [Fact]
    public async Task Export_csv_returns_header_and_rows()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);
        await SeedAggregatedDataAsync(authed);

        var response = await authed.GetAsync("/api/export?format=csv");
        response.EnsureSuccessStatusCode();
        Assert.Equal("text/csv", response.Content.Headers.ContentType?.MediaType);

        var csv = await response.Content.ReadAsStringAsync();
        var lines = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("date,project,language,ide,os,total_seconds", lines[0]);
        Assert.Contains("epoch", lines[1]);
        Assert.Contains("120", lines[1]);
    }

    [Fact]
    public async Task Leaderboard_excludes_opted_out_users()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);
        await SeedAggregatedDataAsync(authed);

        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<EpochDbContext>();
            var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();
            await LeaderboardRunner.RunOnceAsync(db, clock);
        }

        var board = await authed.GetAsync("/api/dashboard/leaderboard");
        var env = await ReadEnvelopeAsync<LeaderboardResponse>(board);
        Assert.Single(env!.Data!.Entries);
        Assert.True(env.Data.Entries[0].IsCurrentUser);

        await authed.PatchAsJsonAsync("/api/settings/profile",
            new UpdateProfileRequest(false, null, null), Json);
        using (var scope = Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<EpochDbContext>();
            var clock = scope.ServiceProvider.GetRequiredService<TimeProvider>();
            await LeaderboardRunner.RunOnceAsync(db, clock);
        }

        var board2 = await CreateClient().GetAsync("/api/leaderboard");
        var env2 = await ReadEnvelopeAsync<LeaderboardResponse>(board2);
        Assert.Empty(env2!.Data!.Entries);
    }
}
