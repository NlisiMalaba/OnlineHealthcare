using HealthPlatform.Application.Admin.Disputes;
using HealthPlatform.Application.Admin.Disputes.AddDisputeResolutionNotes;
using HealthPlatform.Application.Admin.Disputes.CloseDispute;
using HealthPlatform.Application.Admin.Disputes.CreateDispute;
using HealthPlatform.Domain.Disputes;
using FluentValidation.TestHelper;
using Xunit;

namespace HealthPlatform.Tests.Unit.Admin;

public sealed class DisputeCommandValidatorTests
{
    [Fact]
    public void CreateDispute_rejects_same_reporter_and_respondent()
    {
        var userId = Guid.CreateVersion7();
        var validator = new CreateDisputeCommandValidator();

        var result = validator.TestValidate(
            new CreateDisputeCommand(
                userId,
                DisputePartyType.Patient,
                userId,
                DisputePartyType.Doctor,
                "Subject",
                "Description"));

        result.ShouldHaveValidationErrorFor(x => x.ReporterUserId);
    }

    [Fact]
    public void AddNotes_rejects_empty_notes()
    {
        var validator = new AddDisputeResolutionNotesCommandValidator();

        var result = validator.TestValidate(
            new AddDisputeResolutionNotesCommand(Guid.CreateVersion7(), " "));

        result.ShouldHaveValidationErrorFor(x => x.Notes);
    }

    [Fact]
    public void CloseDispute_rejects_empty_admin_user_id()
    {
        var validator = new CloseDisputeCommandValidator();

        var result = validator.TestValidate(
            new CloseDisputeCommand(Guid.CreateVersion7(), Guid.Empty));

        result.ShouldHaveValidationErrorFor(x => x.ClosedByAdminUserId);
    }
}
