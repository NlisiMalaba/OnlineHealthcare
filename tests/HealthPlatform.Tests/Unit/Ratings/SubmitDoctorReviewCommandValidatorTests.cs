using FluentValidation.TestHelper;
using HealthPlatform.Application.Ratings.SubmitDoctorReview;
using HealthPlatform.Domain.Ratings;
using Xunit;

namespace HealthPlatform.Tests.Unit.Ratings;

public sealed class SubmitDoctorReviewCommandValidatorTests
{
    private readonly SubmitDoctorReviewCommandValidator _validator = new();

    [Fact]
    public void Valid_command_passes_validation()
    {
        var result = _validator.TestValidate(
            new SubmitDoctorReviewCommand(Guid.CreateVersion7(), 4, "Great doctor."));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Invalid_rating_fails_validation(int rating)
    {
        var result = _validator.TestValidate(
            new SubmitDoctorReviewCommand(Guid.CreateVersion7(), rating, null));

        result.ShouldHaveValidationErrorFor(x => x.Rating);
    }

    [Fact]
    public void Review_text_exceeding_max_length_fails_validation()
    {
        var result = _validator.TestValidate(
            new SubmitDoctorReviewCommand(
                Guid.CreateVersion7(),
                5,
                new string('x', DoctorReviewPolicies.MaxReviewTextLength + 1)));

        result.ShouldHaveValidationErrorFor(x => x.ReviewText);
    }
}
