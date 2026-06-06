using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Epoch.Core.Dtos;
using Epoch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Epoch.Tests.Integration;

public class ApiKeyAndAccountTests(DatabaseFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Api_key_lifecycle_create_use_revoke()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);

        var created = await authed.PostAsJsonAsync("/api/settings/api-keys", new CreateApiKeyRequest("ci", null), Json);
        var key = (await ReadEnvelopeAsync<CreatedApiKeyResponse>(created))!.Data!;

        var list = await authed.GetAsync("/api/settings/api-keys");
        var keys = (await ReadEnvelopeAsync<List<ApiKeyResponse>>(list))!.Data!;
        Assert.Single(keys);

        var hbClient = CreateClient();
        hbClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key.Key);
        var beat = new HeartbeatRequest(DateTimeOffset.UtcNow, "Rider", "Linux", "p", "C#", "f.cs", 60);
        var used = await hbClient.PostAsJsonAsync("/api/v1/heartbeat", beat, Json);
        Assert.Equal(HttpStatusCode.OK, used.StatusCode);

        var revoke = await authed.DeleteAsync($"/api/settings/api-keys/{key.Id}");
        Assert.Equal(HttpStatusCode.OK, revoke.StatusCode);

        var afterRevoke = await hbClient.PostAsJsonAsync("/api/v1/heartbeat", beat, Json);
        Assert.Equal(HttpStatusCode.Unauthorized, afterRevoke.StatusCode);
    }

    [Fact]
    public async Task Created_api_key_is_never_returned_again()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);

        var created = await authed.PostAsJsonAsync("/api/settings/api-keys", new CreateApiKeyRequest("once", null), Json);
        var plaintext = (await ReadEnvelopeAsync<CreatedApiKeyResponse>(created))!.Data!.Key;

        var listRaw = await (await authed.GetAsync("/api/settings/api-keys")).Content.ReadAsStringAsync();
        Assert.DoesNotContain(plaintext, listRaw);
    }

    [Fact]
    public async Task Profile_update_persists_preferences()
    {
        var authed = CreateClient();
        await RegisterVerifiedUserAsync(authed);

        var patch = await authed.PatchAsJsonAsync("/api/settings/profile",
            new UpdateProfileRequest(false, "de", "dark", "Europe/Berlin"), Json);
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);

        var env = await ReadEnvelopeAsync<AuthUserResponse>(patch);
        Assert.False(env!.Data!.ShowOnLeaderboard);
        Assert.Equal("de", env.Data.PreferredLanguage);
        Assert.Equal("dark", env.Data.PreferredTheme);
        Assert.Equal("Europe/Berlin", env.Data.TimeZone);
    }

    [Fact]
    public async Task Account_deletion_cascades_and_requires_password()
    {
        var authed = CreateClient();
        var (email, password) = await RegisterVerifiedUserAsync(authed);

        await authed.PostAsJsonAsync("/api/settings/api-keys", new CreateApiKeyRequest("k", null), Json);

        var wrong = new HttpRequestMessage(HttpMethod.Delete, "/api/account")
        {
            Content = JsonContent.Create(new DeleteAccountRequest("incorrect"), options: Json)
        };
        Assert.Equal(HttpStatusCode.BadRequest, (await authed.SendAsync(wrong)).StatusCode);

        var correct = new HttpRequestMessage(HttpMethod.Delete, "/api/account")
        {
            Content = JsonContent.Create(new DeleteAccountRequest(password), options: Json)
        };
        Assert.Equal(HttpStatusCode.OK, (await authed.SendAsync(correct)).StatusCode);

        await Factory.WithDbAsync(async db =>
        {
            var normalized = email.ToLowerInvariant();
            Assert.False(await db.Users.AnyAsync(u => u.Email == normalized));
            Assert.False(await db.ApiKeys.AnyAsync());
        });
    }
}
