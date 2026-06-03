using Epoch.Core.Common;
using Epoch.Core.Dtos;
using FluentValidation;

namespace Epoch.Core.Validation;

public class SignupRequestValidator : AbstractValidator<SignupRequest>
{
    public SignupRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(FieldLimits.Email)
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(FieldLimits.PasswordMin)
            .MaximumLength(FieldLimits.PasswordMax);
    }
}

public class VerifyEmailRequestValidator : AbstractValidator<VerifyEmailRequest>
{
    public VerifyEmailRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(FieldLimits.Email)
            .EmailAddress();

        RuleFor(x => x.Code)
            .NotEmpty()
            .Length(FieldLimits.VerificationCode)
            .Matches("^[0-9]{6}$");
    }
}

public class ResendVerificationRequestValidator : AbstractValidator<ResendVerificationRequest>
{
    public ResendVerificationRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(FieldLimits.Email)
            .EmailAddress();
    }
}

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(FieldLimits.Email)
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MaximumLength(FieldLimits.PasswordMax);
    }
}

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .MaximumLength(FieldLimits.PasswordMax);

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(FieldLimits.PasswordMin)
            .MaximumLength(FieldLimits.PasswordMax);
    }
}
