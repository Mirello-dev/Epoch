using Epoch.Core.Common;
using Epoch.Core.Dtos;
using FluentValidation;

namespace Epoch.Core.Validation;

public class CreateApiKeyRequestValidator : AbstractValidator<CreateApiKeyRequest>
{
    public CreateApiKeyRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(FieldLimits.ApiKeyName);

        RuleFor(x => x.ExpiresAt)
            .Must(d => d is null || d > DateTimeOffset.UtcNow)
            .WithMessage("Expiry must be in the future.");
    }
}

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    private static readonly string[] AllowedLanguages = ["en", "de"];
    private static readonly string[] AllowedThemes = ["light", "dark", "system"];

    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.PreferredLanguage)
            .Must(l => l is null || AllowedLanguages.Contains(l))
            .WithMessage("Unsupported language.");

        RuleFor(x => x.PreferredTheme)
            .Must(t => t is null || AllowedThemes.Contains(t))
            .WithMessage("Unsupported theme.");

        RuleFor(x => x.TimeZone)
            .Must(tz => tz is null || (tz.Length <= FieldLimits.TimeZone && TimeZones.IsValid(tz)))
            .WithMessage("Unknown timezone.");

        RuleFor(x => x)
            .Must(x => x.ShowOnLeaderboard is not null
                       || x.PreferredLanguage is not null
                       || x.PreferredTheme is not null
                       || x.TimeZone is not null)
            .WithMessage("At least one field must be provided.");
    }
}

public class DeleteAccountRequestValidator : AbstractValidator<DeleteAccountRequest>
{
    public DeleteAccountRequestValidator()
    {
        RuleFor(x => x.Password).NotEmpty();
    }
}
