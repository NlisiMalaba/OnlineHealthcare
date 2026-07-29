using FluentValidation.TestHelper;
using HealthPlatform.Application.SecondOpinions.RespondToSecondOpinion;
using HealthPlatform.Domain.SecondOpinions;
using Xunit;

namespace HealthPlatform.Tests.Unit.SecondOpinions;

public sealed class RespondToSecondOpinionCommandValidatorTests
{
    private readonly RespondToSecondOpinionCommandValidator _validator = new();

    [Fact]
    public void Accept_requires_clinical_notes()
    {
        var command = new RespondToSecondOpinionCommand(
            Guid.CreateVersion7(),
            SecondOpinionResponseAction.Accept,
            null,
            null);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.ClinicalNotes);
    }

    [Fact]
    public void Decline_requires_decline_reason()
    {
        var command = new RespondToSecondOpinionCommand(
            Guid.CreateVersion7(),
            SecondOpinionResponseAction.Decline,
            null,
            null);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DeclineReason);
    }

    [Fact]
    public void Valid_accept_command_passes_validation()
    {
        var command = new RespondToSecondOpinionCommand(
            Guid.CreateVersion7(),
            SecondOpinionResponseAction.Accept,
            "Recommend follow-up in four weeks.",
            null);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
