using Epoch.Api.RateLimiting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Xunit;

namespace Epoch.Tests.Unit;

public class RateLimiterConfigTests
{
    [Fact]
    public void Configure_sets_429_rejection_and_handler()
    {
        var options = new RateLimiterOptions();
        RateLimiterConfig.Configure(options);

        Assert.Equal(StatusCodes.Status429TooManyRequests, options.RejectionStatusCode);
        Assert.NotNull(options.OnRejected);
    }

    [Fact]
    public void Configure_registers_all_named_policies_without_throwing()
    {
        var options = new RateLimiterOptions();
        var exception = Record.Exception(() => RateLimiterConfig.Configure(options));
        Assert.Null(exception);
    }

    [Fact]
    public void Policy_names_are_distinct()
    {
        var names = new[]
        {
            RateLimiterConfig.Heartbeat,
            RateLimiterConfig.Login,
            RateLimiterConfig.Signup,
            RateLimiterConfig.ResendVerification
        };

        Assert.Equal(names.Length, names.Distinct().Count());
    }
}
