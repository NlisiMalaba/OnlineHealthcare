using FluentValidation;

namespace HealthPlatform.Application.AiAssistant.AskAiAssistant;

public sealed class AskAiAssistantCommandValidator : AbstractValidator<AskAiAssistantCommand>
{
    public AskAiAssistantCommandValidator()
    {
        RuleFor(command => command.Question)
            .NotEmpty()
            .WithErrorCode(AiAssistantErrorCodes.EmptyQuestion)
            .MaximumLength(AiAssistantPolicies.MaxQuestionLength);

        RuleFor(command => command.Language)
            .MaximumLength(AiAssistantPolicies.MaxLanguageLength)
            .When(command => !string.IsNullOrWhiteSpace(command.Language));
    }
}
