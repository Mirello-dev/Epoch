using Epoch.Core.Common;
using Epoch.Core.Dtos;
using FluentValidation;

namespace Epoch.Core.Validation;

public class HeartbeatRequestValidator : AbstractValidator<HeartbeatRequest>
{
    // Heartbeats may arrive late (offline queue sync), but not from the future
    // and not from the distant past. Bounding the timestamp prevents a client
    // from back- or forward-dating activity to forge stats.
    private static readonly TimeSpan FutureSkew = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan MaxAge = TimeSpan.FromDays(14);

    public HeartbeatRequestValidator()
    {
        RuleFor(x => x.Timestamp)
            .NotEmpty()
            .LessThanOrEqualTo(_ => DateTimeOffset.UtcNow.Add(FutureSkew))
                .WithMessage("Timestamp cannot be in the future.")
            .GreaterThanOrEqualTo(_ => DateTimeOffset.UtcNow.Subtract(MaxAge))
                .WithMessage("Timestamp is too far in the past.");
        RuleFor(x => x.Ide).NotEmpty().MaximumLength(FieldLimits.Ide);
        RuleFor(x => x.Os).NotEmpty().MaximumLength(FieldLimits.Os);
        RuleFor(x => x.Project).NotEmpty().MaximumLength(FieldLimits.Project);
        RuleFor(x => x.Language).NotEmpty().MaximumLength(FieldLimits.Language);
        RuleFor(x => x.File).NotEmpty().MaximumLength(FieldLimits.File);
        // Duration is advisory only: the server derives coding time from the
        // gaps between heartbeats and ignores this value for aggregation. It is
        // still bounded so obviously bogus payloads are rejected, and 0 is
        // allowed because a forced heartbeat can legitimately carry no elapsed
        // time.
        RuleFor(x => x.DurationSeconds)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(86400);
    }
}
