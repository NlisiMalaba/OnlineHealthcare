using FluentValidation;

namespace HealthPlatform.Application.EmergencyResponse.TriggerManualSos;

public sealed class TriggerManualSosCommandValidator : AbstractValidator<TriggerManualSosCommand>
{
    public TriggerManualSosCommandValidator()
    {
        RuleFor(command => command.TriggerReason)
            .MaximumLength(500)
            .When(command => !string.IsNullOrWhiteSpace(command.TriggerReason));

        RuleFor(command => command)
            .Must(command => command.Latitude.HasValue == command.Longitude.HasValue)
            .WithMessage("Latitude and longitude must both be provided or both omitted.")
            .WithErrorCode(EmergencyResponseErrorCodes.InvalidLocation);

        RuleFor(command => command.Latitude)
            .InclusiveBetween(-90, 90)
            .When(command => command.Latitude.HasValue);

        RuleFor(command => command.Longitude)
            .InclusiveBetween(-180, 180)
            .When(command => command.Longitude.HasValue);
    }
}
