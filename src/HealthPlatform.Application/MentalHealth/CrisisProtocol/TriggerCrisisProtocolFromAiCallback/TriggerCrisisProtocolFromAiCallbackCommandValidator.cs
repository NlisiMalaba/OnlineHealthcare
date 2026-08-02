using FluentValidation;

namespace HealthPlatform.Application.MentalHealth.CrisisProtocol.TriggerCrisisProtocolFromAiCallback;

public sealed class TriggerCrisisProtocolFromAiCallbackCommandValidator
    : AbstractValidator<TriggerCrisisProtocolFromAiCallbackCommand>
{
    public TriggerCrisisProtocolFromAiCallbackCommandValidator()
    {
        RuleFor(command => command.PatientId)
            .NotEmpty();

        RuleFor(command => command.Source)
            .NotEmpty()
            .MaximumLength(64);

        RuleFor(command => command.MatchedKeywords)
            .NotNull()
            .Must(keywords => keywords.Count > 0)
            .WithMessage("At least one matched keyword is required.");
    }
}
