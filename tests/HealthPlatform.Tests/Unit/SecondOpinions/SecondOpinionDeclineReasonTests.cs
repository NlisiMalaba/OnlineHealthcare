using FluentValidation.TestHelper;
using HealthPlatform.Application.SecondOpinions.RespondToSecondOpinion;
using HealthPlatform.Domain.SecondOpinions;
using Xunit;

namespace HealthPlatform.Tests.Unit.SecondOpinions;

public sealed class SecondOpinionDeclineReasonTests
{
    private readonly RespondToSecondOpinionCommandValidator _validator = new();

    [Fact]
    public void Decline_rejects_empty_reason_on_domain_entity()
    {
        var secondOpinion = SecondOpinion.Request(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            ["diagnoses"],
            DateTime.UtcNow);

        Assert.Throws<ArgumentException>(() => secondOpinion.Decline("   ", DateTime.UtcNow));
    }

    [Fact]
    public void Decline_trims_and_persists_mandatory_reason()
    {
        var secondOpinion = SecondOpinion.Request(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            ["diagnoses"],
            DateTime.UtcNow);
        const string reason = "  Unable to provide second opinion without recent imaging.  ";
        var respondedAtUtc = DateTime.UtcNow;

        secondOpinion.Decline(reason, respondedAtUtc);

        Assert.Equal(SecondOpinionStatus.Declined, secondOpinion.Status);
        Assert.Equal(reason.Trim(), secondOpinion.DeclineReason);
        Assert.Equal(respondedAtUtc, secondOpinion.RespondedAtUtc);
    }

    [Fact]
    public void Decline_command_with_whitespace_only_reason_fails_validation()
    {
        var command = new RespondToSecondOpinionCommand(
            Guid.CreateVersion7(),
            SecondOpinionResponseAction.Decline,
            null,
            "   ");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DeclineReason);
    }

    [Fact]
    public void Valid_decline_command_passes_validation()
    {
        var command = new RespondToSecondOpinionCommand(
            Guid.CreateVersion7(),
            SecondOpinionResponseAction.Decline,
            null,
            "Schedule conflict prevents review at this time.");

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
