using FluentValidation.TestHelper;
using HealthPlatform.Application.Ratings.ListPublishedDoctorReviews;
using Xunit;

namespace HealthPlatform.Tests.Unit.Ratings;

public sealed class ListPublishedDoctorReviewsQueryValidatorTests
{
    private readonly ListPublishedDoctorReviewsQueryValidator _validator = new();

    [Fact]
    public void Valid_query_passes_validation()
    {
        var result = _validator.TestValidate(new ListPublishedDoctorReviewsQuery(Guid.CreateVersion7()));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Empty_doctor_id_fails_validation()
    {
        var result = _validator.TestValidate(new ListPublishedDoctorReviewsQuery(Guid.Empty));
        result.ShouldHaveValidationErrorFor(x => x.DoctorId);
    }
}
