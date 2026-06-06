using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Epoch.Core.Dtos;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Epoch.Tests.Integration;

public class ImportTests(DatabaseFixture fixture) : IntegrationTestBase(fixture)
{
    private static HttpContent FileContent(string body, string fileName, string mediaType)
    {
        var content = new MultipartFormDataContent();
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes(body));
        file.Headers.ContentType = new MediaTypeHeaderValue(mediaType);
        content.Add(file, "file", fileName);
        return content;
    }

    [Fact]
    public async Task Providers_lists_the_epoch_provider()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);

        var response = await authed.GetAsync("/api/import/providers");
        response.EnsureSuccessStatusCode();

        var env = await ReadEnvelopeAsync<ImportProvidersResponse>(response);
        var epoch = Assert.Single(env!.Data!.Providers, p => p.Id == "epoch");
        Assert.Equal("file", epoch.SourceType);
        Assert.Contains("json", epoch.AcceptedFormats);
        Assert.Contains("csv", epoch.AcceptedFormats);
    }

    [Fact]
    public async Task Import_json_heartbeats_rebuilds_the_timeline()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);

        // Two heartbeats 120s apart in the same project aggregate to 120 seconds,
        // since coding time is derived from the gap between them.
        var json = """
        [
          {"timestamp":"2026-01-01T10:00:00Z","ide":"Rider","os":"Linux","project":"epoch","language":"C#","file":"a.cs","duration_seconds":0},
          {"timestamp":"2026-01-01T10:02:00Z","ide":"Rider","os":"Linux","project":"epoch","language":"C#","file":"a.cs","duration_seconds":0}
        ]
        """;

        var response = await authed.PostAsync("/api/import/epoch", FileContent(json, "epoch.json", "application/json"));
        response.EnsureSuccessStatusCode();

        var env = await ReadEnvelopeAsync<ImportResultResponse>(response);
        Assert.Equal(2, env!.Data!.Parsed);
        Assert.Equal(2, env.Data.Imported);

        await Factory.WithDbAsync(async db =>
        {
            var total = await db.DailyStats.SumAsync(s => s.TotalSeconds);
            Assert.Equal(120, total);
        });
    }

    [Fact]
    public async Task Import_csv_is_idempotent_on_reimport()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);

        var csv = "timestamp,ide,os,project,language,file,duration_seconds\n" +
                  "2026-01-01T10:00:00Z,Rider,Linux,epoch,C#,a.cs,0\n" +
                  "2026-01-01T10:02:00Z,Rider,Linux,epoch,C#,a.cs,0\n";

        var first = await authed.PostAsync("/api/import/epoch", FileContent(csv, "epoch.csv", "text/csv"));
        first.EnsureSuccessStatusCode();
        var firstEnv = await ReadEnvelopeAsync<ImportResultResponse>(first);
        Assert.Equal(2, firstEnv!.Data!.Imported);

        // Re-importing the same file inserts nothing new; the totals stay put.
        var second = await authed.PostAsync("/api/import/epoch", FileContent(csv, "epoch.csv", "text/csv"));
        second.EnsureSuccessStatusCode();
        var secondEnv = await ReadEnvelopeAsync<ImportResultResponse>(second);
        Assert.Equal(0, secondEnv!.Data!.Imported);
        Assert.Equal(2, secondEnv.Data.Skipped);

        await Factory.WithDbAsync(async db =>
        {
            Assert.Equal(2, await db.Heartbeats.CountAsync());
            Assert.Equal(120, await db.DailyStats.SumAsync(s => s.TotalSeconds));
        });
    }

    [Fact]
    public async Task Import_unknown_provider_is_rejected()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);

        var response = await authed.PostAsync("/api/import/nope", FileContent("[]", "x.json", "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Export_heartbeats_round_trips_through_import()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);

        var json = """
        [
          {"timestamp":"2026-01-01T10:00:00Z","ide":"Rider","os":"Linux","project":"epoch","language":"C#","file":"a.cs","duration_seconds":0},
          {"timestamp":"2026-01-01T10:02:00Z","ide":"Rider","os":"Linux","project":"epoch","language":"C#","file":"a.cs","duration_seconds":0}
        ]
        """;
        await authed.PostAsync("/api/import/epoch", FileContent(json, "epoch.json", "application/json"));

        // The raw heartbeat export should re-import cleanly as duplicates.
        var exported = await authed.GetStringAsync("/api/export?format=json&dataset=heartbeats");
        var reimport = await authed.PostAsync("/api/import/epoch", FileContent(exported, "epoch.json", "application/json"));
        reimport.EnsureSuccessStatusCode();
        var env = await ReadEnvelopeAsync<ImportResultResponse>(reimport);
        Assert.Equal(2, env!.Data!.Parsed);
        Assert.Equal(0, env.Data.Imported);
    }
}
