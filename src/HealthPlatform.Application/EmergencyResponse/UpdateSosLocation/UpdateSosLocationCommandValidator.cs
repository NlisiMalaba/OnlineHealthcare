using FluentValidation;

namespace HealthPlatform.Application.EmergencyResponse.UpdateSosLocation;

public sealed class UpdateSosLocationCommandValidator : AbstractValidator<UpdateSosLocationCommand>
{
    public UpdateSosLocationCommandValidator()
    {
        RuleFor(command => command.AlertId)
            .NotEmpty();

        RuleFor(command => command.Latitude)
            .InclusiveBetween(-90, 90);

        RuleFor(command => command.Longitude)
            .InclusiveBetween(-180, 180);
    }
}
