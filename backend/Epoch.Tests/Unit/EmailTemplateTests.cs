using Epoch.Infrastructure.Email;
using Mjml.Net;
using Xunit;

namespace Epoch.Tests.Unit;

public class EmailTemplateTests
{
    [Fact]
    public void Verification_mjml_compiles_to_html_with_the_code()
    {
        var renderer = new MjmlRenderer();
        var mjml = EmailTemplates.VerificationMjml("482913", EmailTemplates.VerificationTtlMinutes);

        var html = renderer.Render(mjml, new MjmlOptions { Beautify = false }).Html;

        Assert.StartsWith("<!doctype html>", html, System.StringComparison.OrdinalIgnoreCase);
        Assert.Contains("482913", html);
        Assert.Contains("Verify your email", html);
    }

    [Fact]
    public void Verification_plain_text_contains_code_and_expiry()
    {
        var text = EmailTemplates.VerificationText("482913", 15);

        Assert.Contains("482913", text);
        Assert.Contains("15 minutes", text);
    }
}
