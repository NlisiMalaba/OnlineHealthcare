using FluentValidation.TestHelper;
using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Application.AiAssistant.AskAiAssistant;
using Xunit;

namespace HealthPlatform.Tests.Unit.AiAssistant;

public sealed class AskAiAssistantCommandValidatorTests
{
    [Fact]
    public void Valid_command_passes()
    {
        var validator = new AskAiAssistantCommandValidator();
        var result = validator.TestValidate(new AskAiAssistantCommand("What dosage should I take?", "en"));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Empty_question_fails()
    {
        var validator = new AskAiAssistantCommandValidator();
        var result = validator.TestValidate(new AskAiAssistantCommand("  ", "en"));
        result.ShouldHaveValidationErrorFor(command => command.Question)
            .WithErrorCode(AiAssistantErrorCodes.EmptyQuestion);
    }
}
