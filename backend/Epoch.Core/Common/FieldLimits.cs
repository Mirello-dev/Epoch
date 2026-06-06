namespace Epoch.Core.Common;

/// <summary>
/// String length limits enforced identically by FluentValidation and the
/// database column definitions, keeping validation and schema in lockstep.
/// </summary>
public static class FieldLimits
{
    public const int Email = 256;
    public const int PasswordMin = 8;
    public const int PasswordMax = 128;
    public const int VerificationCode = 6;
    public const int ApiKeyName = 100;
    public const int Ide = 100;
    public const int Os = 100;
    public const int Project = 200;
    public const int Language = 100;
    public const int File = 500;
    public const int Language2Letter = 5;
    public const int Theme = 20;
    public const int TimeZone = 64;
}
