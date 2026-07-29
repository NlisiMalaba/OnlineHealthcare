using FluentValidation.TestHelper;
using HealthPlatform.Application.Ratings.RespondToDoctorReview;
using HealthPlatform.Domain.Ratings;
using Xunit;

namespace HealthPlatform.Tests.Unit.Ratings;

public sealed class RespondToDoctorReviewCommandValidatorTests
{
    private readonly RespondToDoctorReviewCommandValidator _validator = new();

    [Fact]
    public void Validate_accepts_valid_command()
    {
        var result = _validator.TestValidate(
            new RespondToDoctorReviewCommand(Guid.CreateVersion7(), "Thank you for your feedback."));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_rejects_empty_review_id()
    {
        var result = _validator.TestValidate(
            new RespondToDoctorReviewCommand(Guid.Empty, "Thank you for your feedback."));

        result.ShouldHaveValidationErrorFor(x => x.ReviewId);
    }

    [Fact]
    public void Validate_rejects_empty_response_text()
    {
        var result = _validator.TestValidate(
            new RespondToDoctorReviewCommand(Guid.CreateVersion7(), string.Empty));

        result.ShouldHaveValidationErrorFor(x => x.ResponseText);
    }

    [Fact]
    public void Validate_rejects_response_text_over_max_length()
    {
        var result = _validator.TestValidate(
            new RespondToDoctorReviewCommand(
                Guid.CreateVersion7(),
                new string('a', DoctorReviewPolicies.MaxPublicResponseLength + 1)));

        result.ShouldHaveValidationErrorFor(x => x.ResponseText);
    }
}
