using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Epoch.Core.Dtos;
using Epoch.Infrastructure.Data;
using Epoch.Infrastructure.Jobs;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Epoch.Tests.Integration;

public class HeartbeatAndDashboardTests(DatabaseFixture fixture) : IntegrationTestBase(fixture)
{
    private async Task<string> CreateApiKeyAsync(HttpClient authedClient)
    {
        var response = await authedClient.PostAsJsonAsync(
            "/api/settings/api-keys", new CreateApiKeyRequest("test-key", null), Json);
        response.EnsureSuccessStatusCode();
        var envelope = await ReadEnvelopeAsync<CreatedApiKeyResponse>(response);
        return envelope!.Data!.Key;
    }

    private HttpClient ApiKeyClient(string key)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        return client;
    }

    private static HeartbeatRequest Beat(DateTimeOffset ts, string project = "epoch", string lang = "C#") =>
        new(ts, "Rider", "Linux", project, lang, "Program.cs", 120);

    [Fact]
    public async Task Heartbeat_requires_valid_api_key()
    {
        var anonymous = ApiKeyClient("epoch_invalidkey");
        var response = await anonymous.PostAsJsonAsync("/api/v1/heartbeat", Beat(DateTimeOffset.UtcNow), Json);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Heartbeat_ingests_are_not_rate_limited()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);
        var key = await CreateApiKeyAsync(authed);
        var hbClient = ApiKeyClient(key);

        // The active extension pings every couple of minutes; heartbeat ingestion
        // is intentionally not rate limited, so a burst of pings all succeed.
        // Distinct timestamps avoid the server-side idempotency drop for replays.
        var now = DateTimeOffset.UtcNow;
        var first = await hbClient.PostAsJsonAsync("/api/v1/heartbeat", Beat(now.AddSeconds(-2)), Json);
        var second = await hbClient.PostAsJsonAsync("/api/v1/heartbeat", Beat(now.AddSeconds(-1)), Json);
        var third = await hbClient.PostAsJsonAsync("/api/v1/heartbeat", Beat(now), Json);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, third.StatusCode);
    }

    [Fact]
    public async Task Dashboard_reflects_heartbeats_only_after_aggregation()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);
        var key = await CreateApiKeyAsync(authed);
        var hbClient = ApiKeyClient(key);

        // Coding time is the gap between consecutive heartbeats, so two pings
        // 120s apart yield 120 seconds. A single ping would yield nothing.
        var now = DateTimeOffset.UtcNow;
        await hbClient.PostAsJsonAsync("/api/v1/heartbeat", Beat(now.AddSeconds(-120)), Json);
        await hbClient.PostAsJsonAsync("/api/v1/heartbeat", Beat(now), Json);

        var before = await authed.GetAsync("/api/dashboard/stats?range=today");
        var beforeEnv = await ReadEnvelopeAsync<DashboardStatsResponse>(before);
        Assert.Equal(0, beforeEnv!.Data!.TotalSeconds);

        await RunAggregationAsync();

        var after = await authed.GetAsync("/api/dashboard/stats?range=today");
        var afterEnv = await ReadEnvelopeAsync<DashboardStatsResponse>(after);
        Assert.Equal(120, afterEnv!.Data!.TotalSeconds);
        Assert.Equal("epoch", afterEnv.Data.TopProject);
        Assert.Equal("C#", afterEnv.Data.TopLanguage);
        Assert.NotEmpty(afterEnv.Data.Series);
    }

    [Fact]
    public async Task Dashboard_merges_languages_that_differ_only_by_casing()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);
        var key = await CreateApiKeyAsync(authed);
        var hbClient = ApiKeyClient(key);

        // Different editors report the same language with different casing. Each
        // pair of consecutive pings yields 120s attributed to the earlier ping's
        // language; the long gap between the pairs breaks the session so the
        // second pair is attributed to its own casing.
        var now = DateTimeOffset.UtcNow;
        await hbClient.PostAsJsonAsync("/api/v1/heartbeat", Beat(now.AddSeconds(-600), lang: "csharp"), Json);
        await hbClient.PostAsJsonAsync("/api/v1/heartbeat", Beat(now.AddSeconds(-480), lang: "csharp"), Json);
        await hbClient.PostAsJsonAsync("/api/v1/heartbeat", Beat(now.AddSeconds(-120), lang: "CSharp"), Json);
        await hbClient.PostAsJsonAsync("/api/v1/heartbeat", Beat(now, lang: "CSharp"), Json);

        await RunAggregationAsync();

        var stats = await authed.GetAsync("/api/dashboard/stats?range=today");
        var env = await ReadEnvelopeAsync<DashboardStatsResponse>(stats);

        // Both casings collapse into a single bucket holding the combined time.
        var language = Assert.Single(env!.Data!.ByLanguage);
        Assert.Equal(240, language.TotalSeconds);
        Assert.Equal(language.Key, env.Data.TopLanguage);
    }

    [Fact]
    public async Task Aggregation_is_idempotent_across_runs()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);
        var key = await CreateApiKeyAsync(authed);
        var hbClient = ApiKeyClient(key);

        var now = DateTimeOffset.UtcNow;
        await hbClient.PostAsJsonAsync("/api/v1/heartbeat", Beat(now.AddSeconds(-120)), Json);
        await hbClient.PostAsJsonAsync("/api/v1/heartbeat", Beat(now), Json);

        await RunAggregationAsync();
        await RunAggregationAsync();

        var stats = await authed.GetAsync("/api/dashboard/stats?range=today");
        var env = await ReadEnvelopeAsync<DashboardStatsResponse>(stats);
        Assert.Equal(120, env!.Data!.TotalSeconds);
    }

    private async Task RunAggregationAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EpochDbContext>();
        await AggregationRunner.RunOnceAsync(db);
    }
}
