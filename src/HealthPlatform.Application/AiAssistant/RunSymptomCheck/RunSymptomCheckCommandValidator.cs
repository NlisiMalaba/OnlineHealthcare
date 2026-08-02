using FluentValidation;

namespace HealthPlatform.Application.AiAssistant.RunSymptomCheck;

public sealed class RunSymptomCheckCommandValidator : AbstractValidator<RunSymptomCheckCommand>
{
    public RunSymptomCheckCommandValidator()
    {
        RuleFor(command => command.Symptoms)
            .NotNull()
            .Must(symptoms => symptoms.Count <= AiAssistantPolicies.MaxSymptoms)
            .WithMessage($"At most {AiAssistantPolicies.MaxSymptoms} symptoms are allowed.");

        RuleForEach(command => command.Symptoms)
            .MaximumLength(AiAssistantPolicies.MaxSymptomLength);

        RuleFor(command => command.SymptomText)
            .MaximumLength(AiAssistantPolicies.MaxSymptomTextLength)
            .When(command => !string.IsNullOrWhiteSpace(command.SymptomText));

        RuleFor(command => command.VoiceTranscript)
            .MaximumLength(AiAssistantPolicies.MaxSymptomTextLength)
            .When(command => !string.IsNullOrWhiteSpace(command.VoiceTranscript));

        RuleFor(command => command.Language)
            .MaximumLength(AiAssistantPolicies.MaxLanguageLength)
            .When(command => !string.IsNullOrWhiteSpace(command.Language));

        RuleFor(command => command)
            .Must(HasSymptomContent)
            .WithErrorCode(AiAssistantErrorCodes.EmptySymptoms)
            .WithMessage("At least one symptom is required.");

        RuleFor(command => command.InputModality)
            .IsInEnum();
    }

    private static bool HasSymptomContent(RunSymptomCheckCommand command)
    {
        if (command.Symptoms.Any(symptom => !string.IsNullOrWhiteSpace(symptom)))
        {
            return true;
        }

        if (!string.IsNullOrWhiteSpace(command.SymptomText))
        {
            return true;
        }

        return !string.IsNullOrWhiteSpace(command.VoiceTranscript);
    }
}
