using FluentValidation.TestHelper;
using HealthPlatform.Application.SecondOpinions.RequestSecondOpinion;
using Xunit;

namespace HealthPlatform.Tests.Unit.SecondOpinions;

public sealed class RequestSecondOpinionCommandValidatorTests
{
    private readonly RequestSecondOpinionCommandValidator _validator = new();

    [Fact]
    public void Valid_command_passes_validation()
    {
        var command = new RequestSecondOpinionCommand(
            Guid.CreateVersion7(),
            ["diagnoses", "lab_results"]);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Empty_doctor_id_fails_validation()
    {
        var command = new RequestSecondOpinionCommand(Guid.Empty, ["diagnoses"]);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.ConsultingDoctorId);
    }

    [Fact]
    public void Empty_sections_fails_validation()
    {
        var command = new RequestSecondOpinionCommand(Guid.CreateVersion7(), []);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.SharedSections);
    }
}
