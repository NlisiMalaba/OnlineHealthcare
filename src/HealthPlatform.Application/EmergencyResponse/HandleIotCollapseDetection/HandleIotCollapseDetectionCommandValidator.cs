using FluentValidation;

namespace HealthPlatform.Application.EmergencyResponse.HandleIotCollapseDetection;

public sealed class HandleIotCollapseDetectionCommandValidator : AbstractValidator<HandleIotCollapseDetectionCommand>
{
    public HandleIotCollapseDetectionCommandValidator()
    {
        RuleFor(command => command.PatientId)
            .NotEmpty();

        RuleFor(command => command.TriggerReason)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(command => command.BiometricReadingType)
            .MaximumLength(100)
            .When(command => !string.IsNullOrWhiteSpace(command.BiometricReadingType));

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
