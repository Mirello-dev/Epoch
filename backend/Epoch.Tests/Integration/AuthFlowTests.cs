using System.Net;
using System.Net.Http.Json;
using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Xunit;

namespace Epoch.Tests.Integration;

public class AuthFlowTests(DatabaseFixture fixture) : IntegrationTestBase(fixture)
{
    [Fact]
    public async Task Full_flow_signup_verify_login_refresh_logout()
    {
        var client = CreateClient();
        var email = $"flow-{Guid.NewGuid():N}@example.com";

        var signup = await client.PostAsJsonAsync("/api/auth/signup", new SignupRequest(email, "password123"), Json);
        Assert.Equal(HttpStatusCode.OK, signup.StatusCode);

        var code = await CodeForAsync(email);
        Assert.NotNull(code);

        var verify = await client.PostAsJsonAsync("/api/auth/verify-email", new VerifyEmailRequest(email, code!), Json);
        Assert.Equal(HttpStatusCode.OK, verify.StatusCode);
        Assert.Contains(verify.Headers.GetValues("Set-Cookie"), c => c.StartsWith("epoch_access"));

        var logout = await client.PostAsync("/api/auth/logout", null);
        Assert.Equal(HttpStatusCode.OK, logout.StatusCode);

        var freshClient = CreateClient();
        var login = await freshClient.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "password123"), Json);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var refresh = await freshClient.PostAsync("/api/auth/refresh", null);
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
    }

    [Fact]
    public async Task Login_before_verification_returns_email_not_verified()
    {
        var client = CreateClient();
        var email = $"unverified-{Guid.NewGuid():N}@example.com";
        await client.PostAsJsonAsync("/api/auth/signup", new SignupRequest(email, "password123"), Json);

        var login = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "password123"), Json);

        Assert.Equal(HttpStatusCode.Forbidden, login.StatusCode);
        var envelope = await ReadEnvelopeAsync<object>(login);
        Assert.Equal(ErrorCodes.EmailNotVerified, envelope?.Error?.Code);
    }

    [Fact]
    public async Task Duplicate_signup_is_rejected()
    {
        var client = CreateClient();
        var email = $"dupe-{Guid.NewGuid():N}@example.com";
        await client.PostAsJsonAsync("/api/auth/signup", new SignupRequest(email, "password123"), Json);

        var second = await client.PostAsJsonAsync("/api/auth/signup", new SignupRequest(email, "password123"), Json);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        var envelope = await ReadEnvelopeAsync<object>(second);
        Assert.Equal(ErrorCodes.EmailAlreadyExists, envelope?.Error?.Code);
    }

    [Fact]
    public async Task Wrong_verification_code_is_rejected()
    {
        var client = CreateClient();
        var email = $"badcode-{Guid.NewGuid():N}@example.com";
        await client.PostAsJsonAsync("/api/auth/signup", new SignupRequest(email, "password123"), Json);

        var verify = await client.PostAsJsonAsync("/api/auth/verify-email", new VerifyEmailRequest(email, "000000"), Json);

        Assert.Equal(HttpStatusCode.BadRequest, verify.StatusCode);
    }

    [Fact]
    public async Task Change_password_invalidates_old_credentials()
    {
        var client = CreateClient();
        var (email, password) = await RegisterVerifiedUserAsync(client);

        var change = await client.PostAsJsonAsync("/api/auth/change-password",
            new ChangePasswordRequest(password, "newpassword456"), Json);
        Assert.Equal(HttpStatusCode.OK, change.StatusCode);

        var oldLogin = await CreateClient().PostAsJsonAsync("/api/auth/login",
            new LoginRequest(email, password), Json);
        Assert.Equal(HttpStatusCode.Unauthorized, oldLogin.StatusCode);

        var newLogin = await CreateClient().PostAsJsonAsync("/api/auth/login",
            new LoginRequest(email, "newpassword456"), Json);
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);
    }

    [Fact]
    public async Task Security_headers_present_on_responses()
    {
        var response = await CreateClient().GetAsync("/health");
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
        Assert.True(response.Headers.Contains("Referrer-Policy"));
        Assert.True(response.Headers.Contains("Content-Security-Policy"));
    }
}
