using System.Net.Http.Json;
using System.Text.Json;
using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Epoch.Tests.Integration;

[Collection("integration")]
public abstract class IntegrationTestBase : IAsyncLifetime
{
    protected readonly DatabaseFixture Fixture;
    protected readonly EpochApiFactory Factory;

    protected static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    protected IntegrationTestBase(DatabaseFixture fixture)
    {
        Fixture = fixture;
        Factory = fixture.Factory;
    }

    public async Task InitializeAsync() => await Factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // An https base address makes the cookie container send the Secure auth
    // cookies the backend issues; over http they would be silently dropped.
    protected HttpClient CreateClient() =>
        Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
        });

    protected static async Task<ApiResponse<T>?> ReadEnvelopeAsync<T>(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<ApiResponse<T>>(Json);

    /// <summary>Signs a user up, retrieves the code from the DB, and verifies them.</summary>
    protected async Task<(string Email, string Password)> RegisterVerifiedUserAsync(
        HttpClient client, string? email = null, string password = "password123")
    {
        email ??= $"user-{Guid.NewGuid():N}@example.com";

        var signup = await client.PostAsJsonAsync("/api/auth/signup", new SignupRequest(email, password), Json);
        signup.EnsureSuccessStatusCode();

        var code = await CodeForAsync(email);
        var verify = await client.PostAsJsonAsync("/api/auth/verify-email", new VerifyEmailRequest(email, code!), Json);
        verify.EnsureSuccessStatusCode();

        return (email, password);
    }

    protected async Task<string?> CodeForAsync(string email)
    {
        string? code = null;
        await Factory.WithDbAsync(async db =>
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant());
            code = user?.VerificationCode;
        });
        return code;
    }
}
