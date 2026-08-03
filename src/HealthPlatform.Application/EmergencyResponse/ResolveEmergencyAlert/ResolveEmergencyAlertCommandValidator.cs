using FluentValidation;

namespace HealthPlatform.Application.EmergencyResponse.ResolveEmergencyAlert;

public sealed class ResolveEmergencyAlertCommandValidator : AbstractValidator<ResolveEmergencyAlertCommand>
{
    public ResolveEmergencyAlertCommandValidator()
    {
        RuleFor(command => command.AlertId)
            .NotEmpty();

        RuleFor(command => command.RespondingParty)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(command => command.Outcome)
            .NotEmpty()
            .MaximumLength(500);
    }
}
