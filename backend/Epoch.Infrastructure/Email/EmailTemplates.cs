namespace Epoch.Infrastructure.Email;

/// <summary>
/// MJML sources and plain-text fallbacks for every transactional email. MJML is
/// compiled to responsive HTML at send time by the configured renderer.
/// </summary>
public static class EmailTemplates
{
    public const int VerificationTtlMinutes = 15;
    public const string VerificationSubject = "Your Epoch verification code";

    public static string VerificationMjml(string code, int ttlMinutes) => $$"""
        <mjml>
          <mj-head>
            <mj-preview>Your Epoch verification code: {{code}}</mj-preview>
            <mj-attributes>
              <mj-all font-family="Helvetica, Arial, sans-serif" />
            </mj-attributes>
          </mj-head>
          <mj-body background-color="#f5f5f4">
            <mj-section padding="32px 0 8px 0">
              <mj-column>
                <mj-text align="center" font-size="22px" font-weight="700" letter-spacing="1px" color="#1a1a19">epoch</mj-text>
              </mj-column>
            </mj-section>
            <mj-section background-color="#ffffff" border="1px solid #e4e4e7" padding="8px 0 8px 0">
              <mj-column>
                <mj-text font-size="18px" font-weight="600" color="#1a1a19" padding="16px 24px 4px 24px">Verify your email</mj-text>
                <mj-text font-size="14px" line-height="22px" color="#56564f" padding="4px 24px 16px 24px">Use the code below to finish signing in to Epoch. It expires in {{ttlMinutes}} minutes.</mj-text>
                <mj-text align="center" font-family="Courier New, Courier, monospace" font-size="34px" font-weight="700" letter-spacing="8px" color="#1a1a19" padding="8px 24px 8px 24px">{{code}}</mj-text>
                <mj-text font-size="12px" line-height="18px" color="#9a9a92" padding="16px 24px 16px 24px">If you did not request this, you can safely ignore this email.</mj-text>
              </mj-column>
            </mj-section>
            <mj-section padding="16px 0 32px 0">
              <mj-column>
                <mj-text align="center" font-size="11px" color="#9a9a92">© Epoch</mj-text>
              </mj-column>
            </mj-section>
          </mj-body>
        </mjml>
        """;

    public static string VerificationText(string code, int ttlMinutes) =>
        $"Your Epoch verification code is {code}. It expires in {ttlMinutes} minutes. "
        + "If you did not request this, you can safely ignore this email.";
}
