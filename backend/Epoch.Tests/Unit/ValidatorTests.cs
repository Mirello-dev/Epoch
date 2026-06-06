using Epoch.Core.Dtos;
using Epoch.Core.Validation;
using Xunit;

namespace Epoch.Tests.Unit;

public class ValidatorTests
{
    [Theory]
    [InlineData("user@example.com", "password123", true)]
    [InlineData("not-an-email", "password123", false)]
    [InlineData("user@example.com", "short", false)]
    [InlineData("", "password123", false)]
    public void Signup_validates_email_and_password(string email, string password, bool expected)
    {
        var result = new SignupRequestValidator().Validate(new SignupRequest(email, password));
        Assert.Equal(expected, result.IsValid);
    }

    [Theory]
    [InlineData("123456", true)]
    [InlineData("12345", false)]
    [InlineData("abcdef", false)]
    [InlineData("1234567", false)]
    public void VerifyEmail_requires_six_digit_code(string code, bool expected)
    {
        var result = new VerifyEmailRequestValidator().Validate(new VerifyEmailRequest("user@example.com", code));
        Assert.Equal(expected, result.IsValid);
    }

    [Fact]
    public void Login_rejects_empty_password()
    {
        var result = new LoginRequestValidator().Validate(new LoginRequest("user@example.com", ""));
        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("oldpass12", "newpass12", true)]
    [InlineData("oldpass12", "short", false)]
    [InlineData("", "newpass12", false)]
    public void ChangePassword_enforces_new_password_length(string current, string next, bool expected)
    {
        var result = new ChangePasswordRequestValidator().Validate(new ChangePasswordRequest(current, next));
        Assert.Equal(expected, result.IsValid);
    }

    [Theory]
    [InlineData(60, true)]
    [InlineData(0, true)]
    [InlineData(-5, false)]
    [InlineData(100000, false)]
    public void Heartbeat_validates_duration(int duration, bool expected)
    {
        var request = new HeartbeatRequest(
            DateTimeOffset.UtcNow, "VS Code", "Linux", "epoch", "C#", "Program.cs", duration);
        var result = new HeartbeatRequestValidator().Validate(request);
        Assert.Equal(expected, result.IsValid);
    }

    [Fact]
    public void Heartbeat_rejects_missing_project()
    {
        var request = new HeartbeatRequest(
            DateTimeOffset.UtcNow, "VS Code", "Linux", "", "C#", "Program.cs", 60);
        Assert.False(new HeartbeatRequestValidator().Validate(request).IsValid);
    }

    [Theory]
    [InlineData("My Key", true)]
    [InlineData("", false)]
    public void CreateApiKey_requires_name(string name, bool expected)
    {
        var result = new CreateApiKeyRequestValidator().Validate(new CreateApiKeyRequest(name, null));
        Assert.Equal(expected, result.IsValid);
    }

    [Fact]
    public void CreateApiKey_rejects_past_expiry()
    {
        var result = new CreateApiKeyRequestValidator()
            .Validate(new CreateApiKeyRequest("Key", DateTimeOffset.UtcNow.AddDays(-1)));
        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("de", "dark", true)]
    [InlineData("fr", "dark", false)]
    [InlineData("en", "neon", false)]
    public void UpdateProfile_validates_language_and_theme(string lang, string theme, bool expected)
    {
        var result = new UpdateProfileRequestValidator()
            .Validate(new UpdateProfileRequest(true, lang, theme));
        Assert.Equal(expected, result.IsValid);
    }

    [Theory]
    [InlineData("Europe/Berlin", true)]
    [InlineData("America/New_York", true)]
    [InlineData("Mars/Phobos", false)]
    public void UpdateProfile_validates_timezone(string tz, bool expected)
    {
        var result = new UpdateProfileRequestValidator()
            .Validate(new UpdateProfileRequest(null, null, null, tz));
        Assert.Equal(expected, result.IsValid);
    }

    [Fact]
    public void UpdateProfile_requires_at_least_one_field()
    {
        var result = new UpdateProfileRequestValidator()
            .Validate(new UpdateProfileRequest(null, null, null));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void DeleteAccount_requires_password()
    {
        Assert.False(new DeleteAccountRequestValidator().Validate(new DeleteAccountRequest("")).IsValid);
        Assert.True(new DeleteAccountRequestValidator().Validate(new DeleteAccountRequest("secret")).IsValid);
    }
}
