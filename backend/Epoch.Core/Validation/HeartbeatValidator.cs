using Epoch.Core.Common;
using Epoch.Core.Dtos;
using FluentValidation;

namespace Epoch.Core.Validation;

public class HeartbeatRequestValidator : AbstractValidator<HeartbeatRequest>
{
    public HeartbeatRequestValidator()
    {
        RuleFor(x => x.Timestamp).NotEmpty();
        RuleFor(x => x.Ide).NotEmpty().MaximumLength(FieldLimits.Ide);
        RuleFor(x => x.Os).NotEmpty().MaximumLength(FieldLimits.Os);
        RuleFor(x => x.Project).NotEmpty().MaximumLength(FieldLimits.Project);
        RuleFor(x => x.Language).NotEmpty().MaximumLength(FieldLimits.Language);
        RuleFor(x => x.File).NotEmpty().MaximumLength(FieldLimits.File);
        RuleFor(x => x.DurationSeconds)
            .GreaterThan(0)
            .LessThanOrEqualTo(86400);
    }
}
