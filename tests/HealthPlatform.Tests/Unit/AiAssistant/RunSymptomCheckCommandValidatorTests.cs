using FluentValidation.TestHelper;
using HealthPlatform.Application.AiAssistant;
using HealthPlatform.Application.AiAssistant.RunSymptomCheck;
using Xunit;

namespace HealthPlatform.Tests.Unit.AiAssistant;

public sealed class RunSymptomCheckCommandValidatorTests
{
    [Fact]
    public void Valid_command_passes_validation()
    {
        var validator = new RunSymptomCheckCommandValidator();
        var result = validator.TestValidate(
            new RunSymptomCheckCommand(["chest pain"], null, null, AiInputModality.Text, "en"));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Empty_symptoms_fail_validation()
    {
        // Task 31.8: symptom checker with empty symptom list
        var validator = new RunSymptomCheckCommandValidator();
        var result = validator.TestValidate(
            new RunSymptomCheckCommand([], null, null, AiInputModality.Text, "en"));
        Assert.Contains(result.Errors, error => error.ErrorCode == AiAssistantErrorCodes.EmptySymptoms);
    }

    [Fact]
    public void Whitespace_only_symptoms_fail_validation()
    {
        // Task 31.8: symptom checker with empty symptom list
        var validator = new RunSymptomCheckCommandValidator();
        var result = validator.TestValidate(
            new RunSymptomCheckCommand(["  ", "\t"], "   ", null, AiInputModality.Text, "en"));
        Assert.Contains(result.Errors, error => error.ErrorCode == AiAssistantErrorCodes.EmptySymptoms);
    }

    [Fact]
    public void Voice_transcript_alone_is_valid()
    {
        var validator = new RunSymptomCheckCommandValidator();
        var result = validator.TestValidate(
            new RunSymptomCheckCommand([], null, "I have a fever", AiInputModality.Voice, "en"));
        result.ShouldNotHaveAnyValidationErrors();
    }
}
